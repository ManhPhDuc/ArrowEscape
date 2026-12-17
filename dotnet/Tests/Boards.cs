using System;
using System.Collections.Generic;
using ArrowEscape.Core;

namespace ArrowEscape.Tests
{
    /// <summary>Small hand-made boards. An arrow is written as "exit x,y x,y ..." with the head first.</summary>
    internal static class Boards
    {
        public static LevelDefinition Define(int width, int height, params string[] arrows)
        {
            var level = new LevelDefinition { Id = "test", Width = width, Height = height, TimeLimitSeconds = 30 };
            foreach (string text in arrows)
            {
                string[] parts = text.Split(' ');
                var arrow = new ArrowDefinition { Exit = Enum.Parse<Direction>(parts[0], true) };
                for (int i = 1; i < parts.Length; i++)
                {
                    string[] xy = parts[i].Split(',');
                    arrow.Cells.Add(new Cell(int.Parse(xy[0]), int.Parse(xy[1])));
                }
                level.Arrows.Add(arrow);
            }
            return level;
        }

        public static Level Make(int width, int height, params string[] arrows) =>
            Level.Create(Define(width, height, arrows));

        /// <summary>Row of three arrows pointing right. 2 is free, 1 waits for 2, 0 waits for 1.</summary>
        public static Level Chain() => Make(8, 2, "right 1,0 0,0", "right 4,0 3,0", "right 6,0 5,0");

        /// <summary>Two arrows facing each other, plus a free one.</summary>
        public static Level Deadlock() => Make(6, 2, "right 1,0 0,0", "left 4,0 5,0", "left 0,1 1,1");

        public static IEnumerable<GeneratorConfig> RandomConfigs(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return new GeneratorConfig
                {
                    Seed = 5000 + (uint)i,
                    Width = 5 + i % 10,
                    Height = 6 + i * 7 % 15,
                    MaxLength = 4 + i % 9,
                    InteriorWeight = i % 4 * 300
                };
            }
        }
    }
}
