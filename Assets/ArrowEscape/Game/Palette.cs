using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Colours that code needs. The rest are set on the prefabs.</summary>
    public static class Palette
    {
        public static readonly Color Alert = new Color32(0xF0, 0x2D, 0x3A, 0xFF);

        private static readonly Color Orange = new Color32(0xFF, 0x8A, 0x14, 0xFF);
        private static readonly Color Blue = new Color32(0x2A, 0x5B, 0xFF, 0xFF);
        private static readonly Color Green = new Color32(0x17, 0xB8, 0x8F, 0xFF);
        private static readonly Color Magenta = new Color32(0xC9, 0x1A, 0x70, 0xFF);

        private static readonly Color Normal = new Color32(0x2B, 0x7D, 0x6C, 0xFF);
        private static readonly Color Hard = new Color32(0xC7, 0x5A, 0x00, 0xFF);
        private static readonly Color SuperHard = new Color32(0xB0, 0x1E, 0x3C, 0xFF);

        /// <summary>The four hues stay apart under simulated protanopia, deuteranopia and tritanopia.</summary>
        public static Color For(Direction direction)
        {
            switch (direction)
            {
                case Direction.Up: return Orange;
                case Direction.Right: return Blue;
                case Direction.Down: return Green;
                default: return Magenta;
            }
        }

        public static Color For(DifficultyLabel label)
        {
            switch (label)
            {
                case DifficultyLabel.SuperHard: return SuperHard;
                case DifficultyLabel.Hard: return Hard;
                default: return Normal;
            }
        }
    }
}
