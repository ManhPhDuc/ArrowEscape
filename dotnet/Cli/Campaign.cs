using System.Collections.Generic;
using ArrowEscape.Core;

namespace ArrowEscape.Cli
{
    /// <summary>The 12 campaign levels. Difficulty rises to a peak, eases off, then climbs higher.</summary>
    public static class Campaign
    {
        public static IReadOnlyList<GeneratorConfig> Levels()
        {
            const DifficultyLabel normal = DifficultyLabel.Normal;
            const DifficultyLabel hard = DifficultyLabel.Hard;
            const DifficultyLabel superHard = DifficultyLabel.SuperHard;
            return new[]
            {
                Make(1, 1, normal, 5, 6, 5, 100, 6000),
                Make(2, 2, normal, 6, 8, 6, 100, 5500),
                Make(3, 3, normal, 7, 10, 7, 100, 5000),
                Make(4, 4, hard, 9, 12, 9, 400, 5000),
                Make(5, 5, normal, 8, 11, 8, 100, 4500),
                Make(6, 6, hard, 10, 14, 10, 400, 4500),
                Make(7, 7, superHard, 12, 17, 11, 1000, 4500),
                Make(8, 8, normal, 8, 12, 9, 100, 4000),
                Make(9, 9, hard, 11, 15, 11, 400, 4000),
                Make(10, 10, hard, 12, 16, 12, 400, 4000),
                Make(11, 11, normal, 9, 12, 10, 100, 3500),
                Make(12, 12, superHard, 14, 20, 13, 1000, 4000)
            };
        }

        private static GeneratorConfig Make(int number, uint seed, DifficultyLabel target, int width, int height,
            int maxLength, int interiorWeight, int msPerArrow)
        {
            return new GeneratorConfig
            {
                Id = "level-" + number.ToString("00"),
                Seed = seed,
                Target = target,
                Width = width,
                Height = height,
                MaxLength = maxLength,
                InteriorWeight = interiorWeight,
                MsPerArrow = msPerArrow
            };
        }
    }
}
