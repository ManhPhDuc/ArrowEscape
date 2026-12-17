using System.Collections.Generic;

namespace ArrowEscape.Core
{
    /// <summary>
    /// Builds one candidate board by working backwards from the solution.
    ///
    /// Arrows are numbered in the order they are placed, and the board can be solved in the opposite order. That
    /// holds because of one rule: the exit path of arrow k never touches an arrow placed before k. Arrows placed
    /// after k may cover its path, and that is what makes blocking chains. Every step below keeps the rule, so a
    /// candidate never has to be repaired. The solver still checks the result.
    /// </summary>
    internal sealed class LevelBuilder
    {
        public const int MaxExtension = 4;
        private const int TurnPercent = 35;
        private const int Empty = -1;

        private static readonly Direction[] Directions =
        {
            Direction.Up, Direction.Right, Direction.Down, Direction.Left
        };

        private readonly GeneratorConfig _config;
        private readonly Prng _random;
        private readonly List<ArrowDefinition> _arrows = new List<ArrowDefinition>();
        /// <summary>Arrow covering each cell.</summary>
        private readonly int[] _owner;
        /// <summary>Latest arrow whose exit path crosses each cell. Only that arrow or a later one may cover it.</summary>
        private readonly int[] _latestPath;
        private readonly bool[] _deadEnd;

        private LevelBuilder(GeneratorConfig config, Prng random)
        {
            _config = config;
            _random = random;
            int cells = config.Width * config.Height;
            _owner = new int[cells];
            _latestPath = new int[cells];
            _deadEnd = new bool[cells];
            for (int i = 0; i < cells; i++)
            {
                _owner[i] = Empty;
                _latestPath[i] = Empty;
            }
        }

        public static LevelDefinition Build(GeneratorConfig config, Prng random)
        {
            var builder = new LevelBuilder(config, random);
            while (builder.TryPickHead(out Cell head))
            {
                builder.PlaceArrow(head);
            }
            builder.FillHoles();
            builder.ShuffleArrows();

            int arrowCount = builder._arrows.Count;
            return new LevelDefinition
            {
                Id = config.Id,
                Seed = config.Seed,
                Width = config.Width,
                Height = config.Height,
                TimeLimitSeconds = config.TimeLimitSeconds > 0
                    ? config.TimeLimitSeconds
                    : (arrowCount * config.MsPerArrow + 999) / 1000,
                Arrows = builder._arrows
            };
        }

        private bool TryPickHead(out Cell head)
        {
            head = default;
            int best = -1;
            for (int y = 0; y < _config.Height; y++)
            {
                for (int x = 0; x < _config.Width; x++)
                {
                    var cell = new Cell(x, y);
                    if (_owner[Index(cell)] != Empty || _deadEnd[Index(cell)])
                    {
                        continue;
                    }
                    int score = DistanceToBorder(cell) * _config.InteriorWeight + _random.Below(1000);
                    if (score > best)
                    {
                        best = score;
                        head = cell;
                    }
                }
            }
            return best >= 0;
        }

        private void PlaceArrow(Cell head)
        {
            var exits = new List<Direction>();
            foreach (Direction direction in Directions)
            {
                if (IsEmpty(head.Step(Opposite(direction))) && IsPathClear(head, direction))
                {
                    exits.Add(direction);
                }
            }
            if (exits.Count == 0)
            {
                // The board only gets fuller, so this cell can never become a head.
                _deadEnd[Index(head)] = true;
                return;
            }

            int id = _arrows.Count;
            Direction exit = exits[_random.Below(exits.Count)];
            var arrow = new ArrowDefinition { Exit = exit };
            _arrows.Add(arrow);
            for (Cell cell = head.Step(exit); IsInside(cell); cell = cell.Step(exit))
            {
                _latestPath[Index(cell)] = id;
            }
            Cover(arrow, id, head);
            Direction heading = Opposite(exit);
            Cover(arrow, id, head.Step(heading));
            GrowBody(arrow, id, heading);
        }

        private void GrowBody(ArrowDefinition arrow, int id, Direction heading)
        {
            int length = 2 + _random.Below(_config.MaxLength - 1);
            var turns = new List<Direction>();
            while (arrow.Cells.Count < length)
            {
                Cell tail = arrow.Cells[arrow.Cells.Count - 1];
                turns.Clear();
                foreach (Direction direction in Directions)
                {
                    if (direction != heading && CanCover(tail.Step(direction), id))
                    {
                        turns.Add(direction);
                    }
                }
                bool canGoStraight = CanCover(tail.Step(heading), id);
                if (!canGoStraight && turns.Count == 0)
                {
                    return;
                }
                if (turns.Count > 0 && (!canGoStraight || _random.Percent(TurnPercent)))
                {
                    heading = turns[_random.Below(turns.Count)];
                }
                Cover(arrow, id, tail.Step(heading));
            }
        }

        /// <summary>Lengthens tails into the gaps that were too small for an arrow of their own.</summary>
        private void FillHoles()
        {
            int limit = _config.MaxLength + MaxExtension;
            bool changed = true;
            while (changed)
            {
                changed = false;
                for (int id = 0; id < _arrows.Count; id++)
                {
                    ArrowDefinition arrow = _arrows[id];
                    if (arrow.Cells.Count >= limit)
                    {
                        continue;
                    }
                    Cell tail = arrow.Cells[arrow.Cells.Count - 1];
                    int first = _random.Below(Directions.Length);
                    for (int i = 0; i < Directions.Length; i++)
                    {
                        Cell next = tail.Step(Directions[(first + i) % Directions.Length]);
                        if (CanCover(next, id))
                        {
                            Cover(arrow, id, next);
                            changed = true;
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>Placement order is the solution backwards, so ids must not reveal it.</summary>
        private void ShuffleArrows()
        {
            for (int i = _arrows.Count - 1; i > 0; i--)
            {
                int j = _random.Below(i + 1);
                ArrowDefinition swap = _arrows[i];
                _arrows[i] = _arrows[j];
                _arrows[j] = swap;
            }
        }

        private void Cover(ArrowDefinition arrow, int id, Cell cell)
        {
            arrow.Cells.Add(cell);
            _owner[Index(cell)] = id;
        }

        /// <summary>True when covering the cell blocks only arrows that leave after this one.</summary>
        private bool CanCover(Cell cell, int id) => IsEmpty(cell) && _latestPath[Index(cell)] < id;

        private bool IsPathClear(Cell head, Direction exit)
        {
            for (Cell cell = head.Step(exit); IsInside(cell); cell = cell.Step(exit))
            {
                if (_owner[Index(cell)] != Empty)
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsEmpty(Cell cell) => IsInside(cell) && _owner[Index(cell)] == Empty;

        private bool IsInside(Cell cell) =>
            cell.X >= 0 && cell.Y >= 0 && cell.X < _config.Width && cell.Y < _config.Height;

        private int Index(Cell cell) => cell.Y * _config.Width + cell.X;

        private int DistanceToBorder(Cell cell)
        {
            int horizontal = System.Math.Min(cell.X, _config.Width - 1 - cell.X);
            int vertical = System.Math.Min(cell.Y, _config.Height - 1 - cell.Y);
            return System.Math.Min(horizontal, vertical);
        }

        private static Direction Opposite(Direction direction) => (Direction)(((int)direction + 2) % 4);
    }
}
