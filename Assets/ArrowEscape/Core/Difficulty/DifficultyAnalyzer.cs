using System;
using System.Collections.Generic;

namespace ArrowEscape.Core
{
    public enum DifficultyLabel
    {
        Normal,
        Hard,
        SuperHard
    }

    /// <summary>Raw measurements and the two scores built from them. All integers, so every runtime agrees.</summary>
    public sealed class DifficultyReport
    {
        public int ArrowCount;
        /// <summary>Number of waves, which is the length of the longest blocking chain.</summary>
        public int Depth;
        /// <summary>Mean over waves of free arrows / remaining arrows, in thousandths.</summary>
        public int OpennessPermille;
        /// <summary>Corners / cells that could be corners, in thousandths.</summary>
        public int BendPermille;
        /// <summary>0..100, from structure alone.</summary>
        public int StructuralScore;
        /// <summary>From the structural score alone.</summary>
        public DifficultyLabel Label;
        /// <summary>Time available per required step, in milliseconds.</summary>
        public int MsPerStep;
        /// <summary>0..100, reported next to the label and never mixed into it.</summary>
        public int TimePressure;
    }

    /// <summary>
    /// Structural score, 0..100:
    ///   35% depth      = min(1, waves / 16)
    ///   35% tightness  = 1 - mean over waves of (free arrows / remaining arrows)
    ///   20% count      = min(1, arrows / 60)
    ///   10% bend       = corners / cells that could be corners
    /// Labels: Normal below 45, Hard from 45, Super Hard from 60.
    ///
    /// Openness is measured wave by wave: clear every free arrow, then measure again. Waves do not depend on the
    /// order of release, so neither does the score.
    ///
    /// Time pressure, 0..100: 0 at 6 s or more per step, 100 at 1 s or less, linear in between.
    /// </summary>
    public static class DifficultyAnalyzer
    {
        public const int DepthWeight = 35;
        public const int TightnessWeight = 35;
        public const int CountWeight = 20;
        public const int BendWeight = 10;

        public const int DepthReference = 16;
        public const int CountReference = 60;

        public const int HardFrom = 45;
        public const int SuperHardFrom = 60;

        public const int RelaxedMsPerStep = 6000;
        public const int RushedMsPerStep = 1000;

        /// <summary>Throws <see cref="ArgumentException"/> for an unsolvable level.</summary>
        public static DifficultyReport Analyze(Level level) => Analyze(level, LevelSolver.Solve(level));

        /// <summary>Same as <see cref="Analyze(Level)"/> for a caller that already solved the level.</summary>
        public static DifficultyReport Analyze(Level level, Solution solution)
        {
            if (!solution.IsSolvable)
            {
                throw new ArgumentException("Level '" + level.Id + "' has no solution, so it has no difficulty.");
            }

            var report = new DifficultyReport
            {
                ArrowCount = level.Arrows.Count,
                Depth = solution.Waves.Count,
                OpennessPermille = MeasureOpenness(solution.Waves, level.Arrows.Count),
                BendPermille = MeasureBend(level.Arrows),
                MsPerStep = level.TimeLimitSeconds * 1000 / level.Arrows.Count
            };

            int depth = Math.Min(1000, report.Depth * 1000 / DepthReference);
            int tightness = 1000 - report.OpennessPermille;
            int count = Math.Min(1000, report.ArrowCount * 1000 / CountReference);
            report.StructuralScore = (DepthWeight * depth
                                      + TightnessWeight * tightness
                                      + CountWeight * count
                                      + BendWeight * report.BendPermille) / 1000;
            report.Label = LabelFor(report.StructuralScore);

            int pressure = (RelaxedMsPerStep - report.MsPerStep) * 100 / (RelaxedMsPerStep - RushedMsPerStep);
            report.TimePressure = Math.Max(0, Math.Min(100, pressure));
            return report;
        }

        public static DifficultyLabel LabelFor(int structuralScore)
        {
            if (structuralScore >= SuperHardFrom)
            {
                return DifficultyLabel.SuperHard;
            }
            return structuralScore >= HardFrom ? DifficultyLabel.Hard : DifficultyLabel.Normal;
        }

        private static int MeasureOpenness(IReadOnlyList<IReadOnlyList<int>> waves, int remaining)
        {
            int sum = 0;
            foreach (IReadOnlyList<int> wave in waves)
            {
                sum += wave.Count * 1000 / remaining;
                remaining -= wave.Count;
            }
            return sum / waves.Count;
        }

        private static int MeasureBend(IReadOnlyList<Arrow> arrows)
        {
            int corners = 0;
            int possible = 0;
            foreach (Arrow arrow in arrows)
            {
                for (int i = 1; i < arrow.Length - 1; i++)
                {
                    Cell before = arrow.Cells[i - 1];
                    Cell after = arrow.Cells[i + 1];
                    possible++;
                    if (before.X != after.X && before.Y != after.Y)
                    {
                        corners++;
                    }
                }
            }
            return possible == 0 ? 0 : corners * 1000 / possible;
        }
    }
}
