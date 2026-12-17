using System;
using System.Collections.Generic;

namespace ArrowEscape.Core
{
    /// <summary>A chain of adjacent cells, head first, that leaves the board in the Exit direction.</summary>
    public sealed class Arrow
    {
        /// <summary>Index of this arrow in <see cref="Level.Arrows"/>.</summary>
        public int Id { get; }
        public Direction Exit { get; }
        public IReadOnlyList<Cell> Cells { get; }
        public Cell Head => Cells[0];
        public int Length => Cells.Count;

        internal Arrow(int id, Direction exit, Cell[] cells)
        {
            Id = id;
            Exit = exit;
            Cells = Array.AsReadOnly(cells);
        }
    }

    /// <summary>Unvalidated arrow, as read from a file or proposed by the generator.</summary>
    public sealed class ArrowDefinition
    {
        public Direction Exit;
        public List<Cell> Cells = new List<Cell>();
    }

    /// <summary>Unvalidated level. Turn it into a <see cref="Level"/> with <see cref="Level.Create"/>.</summary>
    public sealed class LevelDefinition
    {
        public string Id = "";
        /// <summary>Generator seed, or 0 for a level that was not generated.</summary>
        public uint Seed;
        public int Width;
        public int Height;
        public int TimeLimitSeconds;
        public List<ArrowDefinition> Arrows = new List<ArrowDefinition>();
    }

    /// <summary>Immutable level that has passed validation. Holding one means the data is legal.</summary>
    public sealed class Level
    {
        public const int MaxSize = 64;
        public const int MaxTimeLimitSeconds = 3600;

        public string Id { get; }
        public uint Seed { get; }
        public int Width { get; }
        public int Height { get; }
        public int TimeLimitSeconds { get; }
        public IReadOnlyList<Arrow> Arrows { get; }

        private Level(LevelDefinition definition, Arrow[] arrows)
        {
            Id = definition.Id;
            Seed = definition.Seed;
            Width = definition.Width;
            Height = definition.Height;
            TimeLimitSeconds = definition.TimeLimitSeconds;
            Arrows = Array.AsReadOnly(arrows);
        }

        /// <summary>Validates and copies the definition. Throws <see cref="LevelFormatException"/> with every problem found.</summary>
        public static Level Create(LevelDefinition definition)
        {
            IReadOnlyList<string> problems = LevelValidator.Validate(definition);
            if (problems.Count > 0)
            {
                throw new LevelFormatException(problems);
            }
            var arrows = new Arrow[definition.Arrows.Count];
            for (int id = 0; id < arrows.Length; id++)
            {
                ArrowDefinition source = definition.Arrows[id];
                arrows[id] = new Arrow(id, source.Exit, source.Cells.ToArray());
            }
            return new Level(definition, arrows);
        }

        public bool Contains(Cell cell) => cell.X >= 0 && cell.Y >= 0 && cell.X < Width && cell.Y < Height;
    }

    public sealed class LevelFormatException : Exception
    {
        public IReadOnlyList<string> Problems { get; }

        public LevelFormatException(IReadOnlyList<string> problems)
            : base(string.Join("\n", problems))
        {
            Problems = problems;
        }
    }
}
