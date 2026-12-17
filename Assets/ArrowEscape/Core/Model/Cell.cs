using System;

namespace ArrowEscape.Core
{
    /// <summary>Grid coordinate. X grows right, Y grows up, (0,0) is the bottom-left cell.</summary>
    public readonly struct Cell : IEquatable<Cell>
    {
        public readonly int X;
        public readonly int Y;

        public Cell(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Cell Step(Direction direction)
        {
            switch (direction)
            {
                case Direction.Up: return new Cell(X, Y + 1);
                case Direction.Right: return new Cell(X + 1, Y);
                case Direction.Down: return new Cell(X, Y - 1);
                case Direction.Left: return new Cell(X - 1, Y);
                default: throw new ArgumentOutOfRangeException(nameof(direction));
            }
        }

        public bool Equals(Cell other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is Cell other && Equals(other);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => "(" + X + "," + Y + ")";
        public static bool operator ==(Cell a, Cell b) => a.Equals(b);
        public static bool operator !=(Cell a, Cell b) => !a.Equals(b);
    }

    public enum Direction
    {
        Up,
        Right,
        Down,
        Left
    }
}
