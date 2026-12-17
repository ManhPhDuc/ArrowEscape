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
        /// <summary>Longest arrow the first pass may draw. Filling holes can add up to <see cref="LevelBuilder.MaxExtension"/> cells.</summary>
        public int MaxLength;
        /// <summary>0 starts arrows anywhere. Higher values fill from the centre outwards, which makes longer blocking chains.</summary>
        public int InteriorWeight;
        /// <summary>Fixed clock in seconds, or 0 to derive it from <see cref="MsPerArrow"/>.</summary>
        public int TimeLimitSeconds;
        public int MsPerArrow = 4000;
        public int MaxAttempts = 200;

        /// <summary>Default board for a target difficulty.</summary>
        public static GeneratorConfig For(uint seed, DifficultyLabel target)
        {
            var config = new GeneratorConfig { Seed = seed, Target = target };
            switch (target)
            {
                case DifficultyLabel.Normal:
                    config.SetBoard(8, 11, 8, 100);
                    return config;
                case DifficultyLabel.Hard:
                    config.SetBoard(11, 15, 11, 400);
                    return config;
                case DifficultyLabel.SuperHard:
                    config.SetBoard(14, 20, 13, 1000);
                    return config;
                default:
                    throw new ArgumentOutOfRangeException(nameof(target));
            }
        }

        private void SetBoard(int width, int height, int maxLength, int interiorWeight)
        {
            Width = width;
            Height = height;
            MaxLength = maxLength;
            InteriorWeight = interiorWeight;
        }

        internal void Check()
        {
            Require(Width >= 3 && Width <= Level.MaxSize, "Width must be 3 to " + Level.MaxSize + ".");
            Require(Height >= 3 && Height <= Level.MaxSize, "Height must be 3 to " + Level.MaxSize + ".");
            Require(MaxLength >= 2 && MaxLength <= 64, "MaxLength must be 2 to 64.");
            Require(InteriorWeight >= 0 && InteriorWeight <= 10000, "InteriorWeight must be 0 to 10000.");
            Require(TimeLimitSeconds >= 0, "TimeLimitSeconds cannot be negative.");
            Require(MsPerArrow >= 500 && MsPerArrow <= 60000, "MsPerArrow must be 500 to 60000.");
            Require(MaxAttempts >= 1, "MaxAttempts must be at least 1.");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new ArgumentException(message);
            }
        }
    }
}
