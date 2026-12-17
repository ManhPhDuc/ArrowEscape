using System;
using System.Collections.Generic;

namespace ArrowEscape.Core
{
    public static class LevelValidator
    {
        /// <summary>
        /// Returns every problem, empty when the definition is legal. Checks: id characters, size and time limit in
        /// range, at least one arrow, two or more cells per arrow, cells inside the grid, consecutive cells adjacent,
        /// no cell used twice (by one arrow or by two), Exit continues the last segment (head minus neck),
        /// and no arrow standing in its own exit path.
        /// </summary>
        public static IReadOnlyList<string> Validate(LevelDefinition definition)
        {
            var problems = new List<string>();
            if (!IsPlainId(definition.Id))
            {
                problems.Add("The id must use only letters, digits, '-' and '_'.");
            }
            if (definition.TimeLimitSeconds < 1 || definition.TimeLimitSeconds > Level.MaxTimeLimitSeconds)
            {
                problems.Add("The time limit must be 1 to " + Level.MaxTimeLimitSeconds + " seconds.");
            }
            if (definition.Width < 1 || definition.Width > Level.MaxSize
                || definition.Height < 1 || definition.Height > Level.MaxSize)
            {
                problems.Add("The board must be 1 to " + Level.MaxSize + " cells on each side.");
                return problems;
            }
            if (definition.Arrows.Count == 0)
            {
                problems.Add("The level has no arrows.");
            }

            var owners = new Dictionary<Cell, int>();
            for (int id = 0; id < definition.Arrows.Count; id++)
            {
                CheckArrow(definition, id, owners, problems);
            }
            return problems;
        }

        private static void CheckArrow(LevelDefinition level, int id, Dictionary<Cell, int> owners, List<string> problems)
        {
            ArrowDefinition arrow = level.Arrows[id];
            string name = "Arrow " + id;
            if (!Enum.IsDefined(typeof(Direction), arrow.Exit))
            {
                problems.Add(name + " has an unknown exit direction.");
                return;
            }
            if (arrow.Cells.Count < 2)
            {
                problems.Add(name + " needs at least two cells.");
                return;
            }

            for (int i = 0; i < arrow.Cells.Count; i++)
            {
                Cell cell = arrow.Cells[i];
                if (!IsInside(level, cell))
                {
                    problems.Add(name + " leaves the board at " + cell + ".");
                }
                if (i > 0 && !AreAdjacent(cell, arrow.Cells[i - 1]))
                {
                    problems.Add(name + " has a gap between " + arrow.Cells[i - 1] + " and " + cell + ".");
                }
                if (owners.TryGetValue(cell, out int owner))
                {
                    problems.Add(owner == id
                        ? name + " uses cell " + cell + " twice."
                        : name + " overlaps arrow " + owner + " at " + cell + ".");
                }
                else
                {
                    owners.Add(cell, id);
                }
            }

            Cell head = arrow.Cells[0];
            if (arrow.Cells[1].Step(arrow.Exit) != head)
            {
                problems.Add(name + " must exit in the direction its head points.");
            }
            for (Cell cell = head.Step(arrow.Exit); IsInside(level, cell); cell = cell.Step(arrow.Exit))
            {
                if (arrow.Cells.Contains(cell))
                {
                    problems.Add(name + " blocks its own exit at " + cell + ".");
                    return;
                }
            }
        }

        private static bool IsInside(LevelDefinition level, Cell cell) =>
            cell.X >= 0 && cell.Y >= 0 && cell.X < level.Width && cell.Y < level.Height;

        private static bool AreAdjacent(Cell a, Cell b) =>
            Math.Abs((long)a.X - b.X) + Math.Abs((long)a.Y - b.Y) == 1;

        private static bool IsPlainId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }
            foreach (char c in id)
            {
                bool plain = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_';
                if (!plain)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
