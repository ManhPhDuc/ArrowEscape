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

        private readonly int[] _cells;
        private readonly bool[] _present;

        public Level Level { get; }
        public int RemainingCount { get; private set; }

        public Board(Level level)
        {
            Level = level;
            RemainingCount = level.Arrows.Count;
            _present = new bool[level.Arrows.Count];
            _cells = new int[level.Width * level.Height];
            Array.Fill(_present, true);
            Array.Fill(_cells, Empty);
            foreach (Arrow arrow in level.Arrows)
            {
                Fill(arrow, arrow.Id);
            }
        }

        public Board(Board source)
        {
            Level = source.Level;
            RemainingCount = source.RemainingCount;
            _present = (bool[])source._present.Clone();
            _cells = (int[])source._cells.Clone();
        }

        public bool IsPresent(int arrowId) => _present[arrowId];

        /// <summary>Arrow id at the cell, or <see cref="Empty"/>. Cells outside the board are empty.</summary>
        public int ArrowAt(Cell cell) => Level.Contains(cell) ? _cells[Index(cell)] : Empty;

        public bool TryFindBlocker(int arrowId, out Blocker blocker)
        {
            Arrow arrow = Level.Arrows[arrowId];
            int freeCells = 0;
            for (Cell cell = arrow.Head.Step(arrow.Exit); Level.Contains(cell); cell = cell.Step(arrow.Exit))
            {
                int other = _cells[Index(cell)];
                if (other != Empty)
                {
                    blocker = new Blocker(other, cell, freeCells);
                    return true;
                }
                freeCells++;
            }
            blocker = default;
            return false;
        }

        /// <summary>True when the arrow is present and nothing stands in its way.</summary>
        public bool CanExit(int arrowId) => IsPresent(arrowId) && !TryFindBlocker(arrowId, out _);

        /// <summary>Removes a free arrow. Throws <see cref="InvalidOperationException"/> if it is absent or blocked.</summary>
        public void Release(int arrowId)
        {
            if (!CanExit(arrowId))
            {
                throw new InvalidOperationException("Arrow " + arrowId + " cannot leave the board.");
            }
            _present[arrowId] = false;
            RemainingCount--;
            Fill(Level.Arrows[arrowId], Empty);
        }

        private void Fill(Arrow arrow, int value)
        {
            foreach (Cell cell in arrow.Cells)
            {
                _cells[Index(cell)] = value;
            }
        }

        private int Index(Cell cell) => cell.Y * Level.Width + cell.X;
    }
}
