using System;

namespace ArrowEscape.Core
{
    public sealed class GeneratedLevel
    {
        public Level Level;
        public Solution Solution;
        public DifficultyReport Difficulty;
        /// <summary>Candidates built, including the accepted one.</summary>
        public int Attempts;
    }

    public sealed class GenerationFailedException : Exception
    {
        public GenerationFailedException(string message) : base(message)
        {
        }
    }

    /// <summary>Same config gives the same level, byte for byte, on .NET, Mono and IL2CPP.</summary>
    public static class LevelGenerator
    {
        /// <summary>Returns a solved, replayed level whose measured label equals the target, or throws <see cref="GenerationFailedException"/>.</summary>
        public static GeneratedLevel Generate(GeneratorConfig config)
        {
            config.Check();
            int lowest = int.MaxValue;
            int highest = int.MinValue;
            for (int attempt = 1; attempt <= config.MaxAttempts; attempt++)
            {
                GeneratedLevel candidate = BuildCandidate(config, attempt);
                if (candidate.Difficulty.Label == config.Target)
                {
                    return candidate;
                }
                lowest = Math.Min(lowest, candidate.Difficulty.StructuralScore);
                highest = Math.Max(highest, candidate.Difficulty.StructuralScore);
            }
            throw new GenerationFailedException(
                "No " + config.Target + " level for seed " + config.Seed + " on a " + config.Width + "x" + config.Height
                + " board after " + config.MaxAttempts + " attempts. Structural scores ran from " + lowest + " to " + highest
                + ". Hard starts at " + DifficultyAnalyzer.HardFrom + " and Super Hard at "
                + DifficultyAnalyzer.SuperHardFrom + ".");
        }

        /// <summary>One candidate with no score filter. The benchmark uses this so its sample is not selected by score.</summary>
        public static GeneratedLevel GenerateUnfiltered(GeneratorConfig config)
        {
            config.Check();
            return BuildCandidate(config, 1);
        }

        private static GeneratedLevel BuildCandidate(GeneratorConfig config, int attempt)
        {
            Level level = Level.Create(LevelBuilder.Build(config, new Prng(config.Seed, (ulong)attempt)));
            Solution solution = LevelSolver.Solve(level);
            if (!solution.IsSolvable || !SolutionReplay.Wins(level, solution.Steps, out _))
            {
                throw new InvalidOperationException(
                    "The generator built a level that cannot be won, seed " + config.Seed + ", attempt " + attempt + ".");
            }
            return new GeneratedLevel
            {
                Level = level,
                Solution = solution,
                Difficulty = DifficultyAnalyzer.Analyze(level, solution),
                Attempts = attempt
            };
        }
    }
}
