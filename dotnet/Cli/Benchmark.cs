using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArrowEscape.Core;

namespace ArrowEscape.Cli
{
    /// <summary>
    /// Compares the structural score with how often the simulated player loses, over levels that were not selected
    /// by score. Arrow count is the control: a score that only counts arrows would be pointless.
    /// </summary>
    internal static class Benchmark
    {
        private const int LevelCount = 200;
        private const int GamesPerLevel = 400;
        private const uint FirstSeed = 1000;
        private const int CountGroups = 4;

        private static readonly (int Width, int Height)[] Sizes =
        {
            (6, 8), (8, 11), (9, 13), (10, 14), (12, 16), (13, 18), (14, 20), (16, 22)
        };

        private static readonly int[] InteriorWeights = { 0, 100, 200, 400, 1000 };

        private sealed class Sample
        {
            public GeneratorConfig Config;
            public Level Level;
            public DifficultyReport Report;
            public int LostHearts;
            public int LostTime;
            public double LossRate => (LostHearts + LostTime) / (double)GamesPerLevel;
        }

        public static int Run(string directory)
        {
            Directory.CreateDirectory(directory);
            var samples = new Sample[LevelCount];
            Parallel.For(0, LevelCount, i => samples[i] = Measure(i));

            File.WriteAllText(Path.Combine(directory, "benchmark.csv"), ToCsv(samples));
            string summary = Summarize(samples);
            File.WriteAllText(Path.Combine(directory, "results.txt"), summary);
            Console.Write(summary);
            return 0;
        }

        private static Sample Measure(int index)
        {
            (int width, int height) = Sizes[index % Sizes.Length];
            var config = new GeneratorConfig
            {
                Id = "benchmark-" + index.ToString("000", CultureInfo.InvariantCulture),
                Seed = FirstSeed + (uint)index,
                Width = width,
                Height = height,
                MaxLength = Math.Min(13, width),
                InteriorWeight = InteriorWeights[index / Sizes.Length % InteriorWeights.Length]
            };
            GeneratedLevel generated = LevelGenerator.GenerateUnfiltered(config);
            var sample = new Sample { Config = config, Level = generated.Level, Report = generated.Difficulty };
            for (int game = 0; game < GamesPerLevel; game++)
            {
                switch (SimulatedPlayer.Play(generated.Level, config.Seed, game))
                {
                    case SessionStatus.OutOfHearts: sample.LostHearts++; break;
                    case SessionStatus.OutOfTime: sample.LostTime++; break;
                }
            }
            return sample;
        }

        private static string ToCsv(IEnumerable<Sample> samples)
        {
            var csv = new StringBuilder("id,seed,width,height,interior_weight,arrows,depth,openness_permille,bend_permille,"
                + "structural_score,label,time_limit_s,ms_per_step,time_pressure,games,lost_hearts,lost_time,loss_rate\n");
            foreach (Sample s in samples)
            {
                DifficultyReport r = s.Report;
                csv.Append(string.Join(",", s.Level.Id, s.Config.Seed, s.Level.Width, s.Level.Height,
                    s.Config.InteriorWeight, r.ArrowCount, r.Depth, r.OpennessPermille, r.BendPermille, r.StructuralScore,
                    r.Label, s.Level.TimeLimitSeconds, r.MsPerStep, r.TimePressure, GamesPerLevel, s.LostHearts,
                    s.LostTime, Number(s.LossRate, "0.0000"))).Append('\n');
            }
            return csv.ToString();
        }

        private static string Summarize(Sample[] samples)
        {
            double[] loss = samples.Select(s => s.LossRate).ToArray();
            double[] score = samples.Select(s => (double)s.Report.StructuralScore).ToArray();
            double[] count = samples.Select(s => (double)s.Report.ArrowCount).ToArray();
            double[] depth = samples.Select(s => (double)s.Report.Depth).ToArray();
            double[] openness = samples.Select(s => (double)s.Report.OpennessPermille).ToArray();
            double scoreLoss = Statistics.Spearman(score, loss);
            double countLoss = Statistics.Spearman(count, loss);

            var text = new StringBuilder();
            text.Append(LevelCount + " levels, not filtered by score. " + GamesPerLevel + " simulated games per level.\n\n");
            text.Append("Loss rate: min " + Percent(loss.Min()) + ", median " + Percent(Statistics.Median(loss))
                + ", max " + Percent(loss.Max()) + ". Levels never lost: " + loss.Count(v => v == 0)
                + ". Levels always lost: " + loss.Count(v => v == 1) + ".\n");
            text.Append("Losses by hearts: " + samples.Sum(s => s.LostHearts) + ". Losses by time: "
                + samples.Sum(s => s.LostTime) + ".\n\n");
            foreach (DifficultyLabel label in new[] { DifficultyLabel.Normal, DifficultyLabel.Hard, DifficultyLabel.SuperHard })
            {
                double[] rates = samples.Where(s => s.Report.Label == label).Select(s => s.LossRate).ToArray();
                text.Append(label + ": " + rates.Length + " levels"
                    + (rates.Length == 0 ? "" : ", mean loss rate " + Percent(rates.Average())) + "\n");
            }

            text.Append("\nSpearman correlation with loss rate\n");
            text.Append("  structural score           " + Signed(scoreLoss) + "\n");
            text.Append("  arrow count alone          " + Signed(countLoss) + "\n");
            text.Append("  depth alone                " + Signed(Statistics.Spearman(depth, loss)) + "\n");
            text.Append("  openness alone             " + Signed(Statistics.Spearman(openness, loss)) + "\n");
            text.Append("  structural score, with arrow count held fixed (partial)  "
                + Signed(Statistics.Partial(scoreLoss, Statistics.Spearman(score, count), countLoss)) + "\n");

            text.Append("\nInside groups of similar arrow count\n");
            Sample[] byCount = samples.OrderBy(s => s.Report.ArrowCount).ThenBy(s => s.Config.Seed).ToArray();
            int groupSize = LevelCount / CountGroups;
            for (int g = 0; g < CountGroups; g++)
            {
                Sample[] group = byCount.Skip(g * groupSize).Take(groupSize).ToArray();
                double rho = Statistics.Spearman(group.Select(s => (double)s.Report.StructuralScore).ToArray(),
                    group.Select(s => s.LossRate).ToArray());
                text.Append("  " + group[0].Report.ArrowCount + " to " + group[group.Length - 1].Report.ArrowCount
                    + " arrows: " + Signed(rho) + " (" + group.Length + " levels)\n");
            }
            return text.ToString();
        }

        private static string Percent(double value) => Number(value * 100, "0.0") + "%";
        private static string Signed(double value) => Number(value, "+0.00;-0.00");
        private static string Number(double value, string format) => value.ToString(format, CultureInfo.InvariantCulture);
    }
}
