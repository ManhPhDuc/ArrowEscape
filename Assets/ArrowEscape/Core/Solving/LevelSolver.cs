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
        public static Solution Solve(Board board)
        {
            var remaining = new Board(board);
            var steps = new List<int>();
            var waves = new List<IReadOnlyList<int>>();
            while (remaining.RemainingCount > 0)
            {
                List<int> wave = FindFreeArrows(remaining);
                if (wave.Count == 0)
                {
                    break;
                }
                foreach (int arrowId in wave)
                {
                    remaining.Release(arrowId);
                }
                steps.AddRange(wave);
                waves.Add(wave);
            }
            return new Solution(steps, waves, FindPresentArrows(remaining));
        }

        private static List<int> FindFreeArrows(Board board)
        {
            List<int> arrows = FindPresentArrows(board);
            arrows.RemoveAll(arrowId => !board.CanExit(arrowId));
            return arrows;
        }

        private static List<int> FindPresentArrows(Board board)
        {
            var arrows = new List<int>();
            for (int arrowId = 0; arrowId < board.Level.Arrows.Count; arrowId++)
            {
                if (board.IsPresent(arrowId))
                {
                    arrows.Add(arrowId);
                }
            }
            return arrows;
        }
    }

    public static class SolutionReplay
    {
        /// <summary>Plays the steps through a fresh <see cref="GameSession"/>. True only if every tap releases and the session is won.</summary>
        public static bool Wins(Level level, IReadOnlyList<int> steps, out string problem)
        {
            var session = new GameSession(level);
            for (int i = 0; i < steps.Count; i++)
            {
                int arrowId = steps[i];
                if (arrowId < 0 || arrowId >= level.Arrows.Count)
                {
                    problem = "Step " + i + " names arrow " + arrowId + ", which does not exist.";
                    return false;
                }
                TapOutcome outcome = session.Tap(arrowId).Outcome;
                if (outcome != TapOutcome.Released)
                {
                    problem = "Step " + i + " taps arrow " + arrowId + ", but the result is " + outcome + ".";
                    return false;
                }
            }
            problem = session.Status == SessionStatus.Won
                ? null
                : session.Board.RemainingCount + " arrows are left after the last step.";
            return problem == null;
        }
    }
}
