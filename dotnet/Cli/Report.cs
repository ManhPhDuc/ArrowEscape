using System;
using System.Text;
using ArrowEscape.Core;

namespace ArrowEscape.Cli
{
    /// <summary>Plain-text output for the terminal.</summary>
    internal static class Report
    {
        private const string Row = "{0,-18} {1,6} {2,7} {3,6} {4,9} {5,6} {6,9} {7,-10} {8,5} {9,9}";

        public static void PrintHeader()
        {
            Console.WriteLine(Row, "level", "size", "arrows", "depth", "openness", "bend", "structure", "label", "time", "pressure");
        }

        public static void PrintRow(Level level, DifficultyReport report)
        {
            Console.WriteLine(Row, level.Id, level.Width + "x" + level.Height, report.ArrowCount, report.Depth,
                report.OpennessPermille, report.BendPermille, report.StructuralScore, report.Label,
                level.TimeLimitSeconds + "s", report.TimePressure);
        }

        /// <summary>Heads are ^ > v &lt;, bodies are letters, free cells are dots.</summary>
        public static string Draw(Level level)
        {
            var grid = new char[level.Width, level.Height];
            foreach (Arrow arrow in level.Arrows)
            {
                foreach (Cell cell in arrow.Cells)
                {
                    grid[cell.X, cell.Y] = (char)('a' + arrow.Id % 26);
                }
                grid[arrow.Head.X, arrow.Head.Y] = "^>v<"[(int)arrow.Exit];
            }
            var text = new StringBuilder();
            for (int y = level.Height - 1; y >= 0; y--)
            {
                for (int x = 0; x < level.Width; x++)
                {
                    text.Append(grid[x, y] == 0 ? '.' : grid[x, y]).Append(x == level.Width - 1 ? '\n' : ' ');
                }
            }
            return text.ToString();
        }
    }
}
