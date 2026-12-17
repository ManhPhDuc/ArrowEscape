using System.Collections.Generic;
using ArrowEscape.Core;

namespace ArrowEscape.Cli
{
    /// <summary>The 12 campaign levels. Difficulty rises to a peak, eases off, then climbs higher.
    /// Seeds were picked from 1 to 400 for full boards, few two-cell arrows and the score each slot needs.</summary>
    public static class Campaign
    {
        public static IReadOnlyList<GeneratorConfig> Levels()
        {
            const DifficultyLabel normal = DifficultyLabel.Normal;
            const DifficultyLabel hard = DifficultyLabel.Hard;
            const DifficultyLabel superHard = DifficultyLabel.SuperHard;
            return new[]
            {
                Make(1, 138, normal, 5, 6, 5, 100, 6000),
                Make(2, 400, normal, 6, 8, 6, 100, 5500),
                Make(3, 218, normal, 7, 10, 7, 200, 5000),
                Make(4, 258, hard, 9, 12, 9, 400, 5000),
                Make(5, 370, normal, 8, 11, 8, 100, 4500),
                Make(6, 133, hard, 10, 14, 9, 400, 4500),
                Make(7, 229, superHard, 12, 17, 11, 1000, 4500),
                Make(8, 58, normal, 8, 12, 9, 100, 4000),
                Make(9, 57, hard, 11, 15, 10, 400, 4000),
                Make(10, 337, hard, 12, 16, 10, 1000, 4000),
                Make(11, 126, normal, 9, 12, 9, 200, 4000),
                Make(12, 93, superHard, 14, 20, 12, 1000, 4000)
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
