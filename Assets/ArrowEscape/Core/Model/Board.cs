using System;

namespace ArrowEscape.Core
{
    /// <summary>The first obstacle between an arrow's head and the edge of the board.</summary>
    public readonly struct Blocker
    {
        public readonly int ArrowId;
        public readonly Cell Cell;
        /// <summary>Free cells between the head and the obstacle. Zero means they touch.</summary>
        public readonly int FreeCells;

        public Blocker(int arrowId, Cell cell, int freeCells)
        {
            ArrowId = arrowId;
            Cell = cell;
            FreeCells = freeCells;
        }
    }

    /// <summary>Mutable occupancy of one level. Arrows can only leave, so a free arrow stays free.</summary>
    public sealed class Board
    {
        public const int Empty = -1;

        public Level Level { get; }
        public int RemainingCount => throw new NotImplementedException();

        public Board(Level level) => throw new NotImplementedException();

        public bool IsPresent(int arrowId) => throw new NotImplementedException();

        /// <summary>Arrow id at the cell, or <see cref="Empty"/>. Cells outside the board are empty.</summary>
        public int ArrowAt(Cell cell) => throw new NotImplementedException();

        public bool TryFindBlocker(int arrowId, out Blocker blocker) => throw new NotImplementedException();

        /// <summary>True when the arrow is present and nothing stands in its way.</summary>
        public bool CanExit(int arrowId) => throw new NotImplementedException();

        /// <summary>Removes a free arrow. Throws <see cref="InvalidOperationException"/> if it is absent or blocked.</summary>
        public void Release(int arrowId) => throw new NotImplementedException();
    }
}
