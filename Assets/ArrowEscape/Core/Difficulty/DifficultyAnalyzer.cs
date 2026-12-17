using System;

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

    public static class DifficultyAnalyzer
    {
        /// <summary>Throws <see cref="ArgumentException"/> for an unsolvable level.</summary>
        public static DifficultyReport Analyze(Level level) => throw new NotImplementedException();
    }
}
