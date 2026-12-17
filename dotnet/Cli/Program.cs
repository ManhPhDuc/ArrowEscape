using System;
using System.Collections.Generic;
using System.IO;
using ArrowEscape.Core;

namespace ArrowEscape.Cli
{
    internal static class Program
    {
        private const string Usage = @"Arrow Escape level tools

  generate --seed N --difficulty normal|hard|superhard [--width N --height N] [--time SECONDS] [--out FILE]
  analyze FILE...          measure difficulty
  solve FILE               print the solution, or the arrows that are stuck
  campaign --out DIR       write the 12 campaign levels
  benchmark --out DIR      generate 200 unfiltered levels and play them with the simulated player
";

        private static int Main(string[] args)
        {
            try
            {
                return Run(args);
            }
            catch (Exception error) when (error is ArgumentException || error is IOException
                                          || error is UnauthorizedAccessException
                                          || error is LevelFormatException || error is GenerationFailedException)
            {
                Console.Error.WriteLine("error: " + error.Message);
                return 1;
            }
        }

        private static int Run(string[] args)
        {
            if (args.Length == 0)
            {
                Console.Error.Write(Usage);
                return 2;
            }
            switch (args[0])
            {
                case "generate":
                    return Generate(new Options(args, 0, "seed", "difficulty", "width", "height", "time", "out"));
                case "analyze": return Analyze(new Options(args, int.MaxValue));
                case "solve": return Solve(new Options(args, 1));
                case "campaign": return WriteCampaign(new Options(args, 0, "out"));
                case "benchmark": return Benchmark.Run(new Options(args, 0, "out").Required("out"));
                case "help":
                case "--help":
                    Console.Write(Usage);
                    return 0;
                default:
                    throw new ArgumentException("Unknown command '" + args[0] + "'. Run with --help.");
            }
        }

        private static int Generate(Options options)
        {
            uint seed = options.UInt("seed");
            GeneratorConfig config = GeneratorConfig.For(seed, ParseDifficulty(options.Required("difficulty")));
            config.Width = options.Int("width", config.Width);
            config.Height = options.Int("height", config.Height);
            config.TimeLimitSeconds = options.Int("time", config.TimeLimitSeconds);

            GeneratedLevel generated = LevelGenerator.Generate(config);
            string path = options.Optional("out");
            if (path == null)
            {
                Console.Write(LevelJson.Write(generated.Level));
                return 0;
            }
            File.WriteAllText(path, LevelJson.Write(generated.Level));
            Report.PrintHeader();
            Report.PrintRow(generated.Level, generated.Difficulty);
            Console.WriteLine();
            Console.Write(Report.Draw(generated.Level));
            return 0;
        }

        private static int Analyze(Options options)
        {
            RequireFiles(options);
            Report.PrintHeader();
            foreach (string file in options.Files)
            {
                Level level = LevelJson.Read(File.ReadAllText(file));
                Report.PrintRow(level, DifficultyAnalyzer.Analyze(level));
            }
            return 0;
        }

        private static int Solve(Options options)
        {
            RequireFiles(options);
            Level level = LevelJson.Read(File.ReadAllText(options.Files[0]));
            Console.Write(Report.Draw(level));
            Solution solution = LevelSolver.Solve(level);
            if (!solution.IsSolvable)
            {
                Console.WriteLine("No solution. These arrows block each other: " + string.Join(", ", solution.Stuck));
                return 1;
            }
            for (int i = 0; i < solution.Waves.Count; i++)
            {
                Console.WriteLine("Wave " + (i + 1) + ": " + string.Join(", ", solution.Waves[i]));
            }
            bool wins = SolutionReplay.Wins(level, solution.Steps, out string problem);
            Console.WriteLine(wins ? "Replay: won in " + solution.Steps.Count + " steps." : "Replay failed: " + problem);
            return wins ? 0 : 1;
        }

        private static int WriteCampaign(Options options)
        {
            string directory = options.Required("out");
            Directory.CreateDirectory(directory);
            Report.PrintHeader();
            foreach (GeneratorConfig config in Campaign.Levels())
            {
                GeneratedLevel generated = LevelGenerator.Generate(config);
                File.WriteAllText(Path.Combine(directory, config.Id + ".json"), LevelJson.Write(generated.Level));
                Report.PrintRow(generated.Level, generated.Difficulty);
            }
            return 0;
        }

        private static void RequireFiles(Options options)
        {
            if (options.Files.Count == 0)
            {
                throw new ArgumentException("Name at least one level file.");
            }
        }

        private static DifficultyLabel ParseDifficulty(string text)
        {
            switch (text.ToLowerInvariant())
            {
                case "normal": return DifficultyLabel.Normal;
                case "hard": return DifficultyLabel.Hard;
                case "superhard": return DifficultyLabel.SuperHard;
                default: throw new ArgumentException("Difficulty must be normal, hard or superhard.");
            }
        }
    }

    /// <summary>Splits "--name value" pairs from file arguments and refuses whatever the command does not use.</summary>
    internal sealed class Options
    {
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

        public List<string> Files { get; } = new List<string>();

        public Options(string[] args, int maxFiles, params string[] names)
        {
            for (int i = 1; i < args.Length; i++)
            {
                if (!args[i].StartsWith("--", StringComparison.Ordinal))
                {
                    if (Files.Count == maxFiles)
                    {
                        throw new ArgumentException("Unexpected argument '" + args[i] + "'. Run with --help.");
                    }
                    Files.Add(args[i]);
                    continue;
                }
                string name = args[i].Substring(2);
                if (Array.IndexOf(names, name) < 0)
                {
                    throw new ArgumentException("Unknown option " + args[i] + ". Run with --help.");
                }
                if (i + 1 == args.Length)
                {
                    throw new ArgumentException("Option " + args[i] + " needs a value.");
                }
                if (!_values.TryAdd(name, args[++i]))
                {
                    throw new ArgumentException("Option --" + name + " is given twice.");
                }
            }
        }

        public string Optional(string name) => _values.TryGetValue(name, out string value) ? value : null;

        public string Required(string name) =>
            Optional(name) ?? throw new ArgumentException("Option --" + name + " is required.");

        public uint UInt(string name) =>
            uint.TryParse(Required(name), out uint value)
                ? value
                : throw new ArgumentException("Option --" + name + " must be a whole number from 0 to " + uint.MaxValue + ".");

        public int Int(string name, int fallback)
        {
            string text = Optional(name);
            if (text == null)
            {
                return fallback;
            }
            return int.TryParse(text, out int value)
                ? value
                : throw new ArgumentException("Option --" + name + " must be a whole number.");
        }
    }
}
