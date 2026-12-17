using System;
using System.Collections.Generic;

namespace ArrowEscape.Core
{
    public sealed class Solution
    {
        public bool IsSolvable => Stuck.Count == 0;
        /// <summary>Arrow ids in release order. Complete only when solvable.</summary>
        public IReadOnlyList<int> Steps { get; }
        /// <summary>Waves[k] holds the arrows that are free once waves 0..k-1 have left, in ascending id.</summary>
        public IReadOnlyList<IReadOnlyList<int>> Waves { get; }
        /// <summary>Arrows that can never leave, in ascending id. Empty when solvable.</summary>
        public IReadOnlyList<int> Stuck { get; }

        public Solution(IReadOnlyList<int> steps, IReadOnlyList<IReadOnlyList<int>> waves, IReadOnlyList<int> stuck)
        {
            Steps = steps;
            Waves = waves;
            Stuck = stuck;
        }
    }

    /// <summary>
    /// Greedy solver. Releasing an arrow only empties cells, so a free arrow stays free and no choice can be wrong.
    /// Greedy release is therefore complete, and every solution has exactly one step per arrow.
    /// </summary>
    public static class LevelSolver
    {
        public static Solution Solve(Level level) => Solve(new Board(level));

        /// <summary>Solves from the board's current state without changing it. Steps list the waves in order.</summary>
        public static Solution Solve(Board board) => throw new NotImplementedException();
    }

    public static class SolutionReplay
    {
        /// <summary>Plays the steps through a fresh <see cref="GameSession"/>. True only if every tap releases and the session is won.</summary>
        public static bool Wins(Level level, IReadOnlyList<int> steps, out string problem) => throw new NotImplementedException();
    }
}
