using System;

namespace ArrowEscape.Core
{
    public sealed class GeneratorConfig
    {
        public string Id = "generated";
        public uint Seed;
        public DifficultyLabel Target;
        public int Width;
        public int Height;
        public int TimeLimitSeconds;
        public int MaxAttempts;

        /// <summary>Default board size, time limit and attempt budget for a target difficulty.</summary>
        public static GeneratorConfig For(uint seed, DifficultyLabel target) => throw new NotImplementedException();
    }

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
        public static GeneratedLevel Generate(GeneratorConfig config) => throw new NotImplementedException();

        /// <summary>One candidate with no score filter. The benchmark uses this so its sample is not selected by score.</summary>
        public static GeneratedLevel GenerateUnfiltered(GeneratorConfig config) => throw new NotImplementedException();
    }
}
