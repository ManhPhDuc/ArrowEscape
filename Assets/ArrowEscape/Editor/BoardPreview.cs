using ArrowEscape.Core;
using ArrowEscape.Game;
using UnityEngine;
using UnityEngine.UIElements;

namespace ArrowEscape.Editor
{
    /// <summary>Flat drawing of a board. The next arrow has an outline and a line along its exit path.</summary>
    internal sealed class BoardPreview : VisualElement
    {
        private const float Padding = 24f;

        private static readonly Color Background = new Color32(0xEE, 0xF3, 0xF9, 0xFF);
        private static readonly Color Grid = new Color32(0xC3, 0xCF, 0xDD, 0xFF);
        private static readonly Color Highlight = new Color32(0x14, 0x21, 0x3D, 0xFF);

        private Board _board;
        private int _next;

        public BoardPreview()
        {
            style.flexGrow = 1;
            style.backgroundColor = Background;
            generateVisualContent += Draw;
        }

        public void Show(Board board, int nextArrow)
        {
            _board = board;
            _next = nextArrow;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            if (_board == null)
            {
                return;
            }
            Painter2D painter = context.painter2D;
            float size = CellSize();
            painter.fillColor = Grid;
            for (int x = 0; x < _board.Level.Width; x++)
            {
                for (int y = 0; y < _board.Level.Height; y++)
                {
                    painter.BeginPath();
                    painter.Arc(ToPanel(new Cell(x, y)), size * 0.06f, 0f, 360f);
                    painter.Fill();
                }
            }
            foreach (Arrow arrow in _board.Level.Arrows)
            {
                if (_board.IsPresent(arrow.Id) && arrow.Id != _next)
                {
                    DrawArrow(painter, arrow, Palette.For(arrow.Exit), size * 0.3f);
                }
            }
            if (_next != GameSession.NoArrow)
            {
                Arrow arrow = _board.Level.Arrows[_next];
                DrawExitPath(painter, arrow, size);
                DrawArrow(painter, arrow, Highlight, size * 0.62f);
                DrawArrow(painter, arrow, Palette.For(arrow.Exit), size * 0.36f);
            }
        }

        private void DrawArrow(Painter2D painter, Arrow arrow, Color color, float width)
        {
            Vector2 head = ToPanel(arrow.Head);
            Vector2 forward = ToPanel(arrow.Head.Step(arrow.Exit)) - head;
            Vector2 side = new Vector2(-forward.y, forward.x);

            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.lineJoin = LineJoin.Round;
            painter.lineCap = LineCap.Round;
            painter.BeginPath();
            painter.MoveTo(ToPanel(arrow.Cells[arrow.Length - 1]));
            for (int i = arrow.Length - 2; i >= 0; i--)
            {
                painter.LineTo(ToPanel(arrow.Cells[i]));
            }
            painter.Stroke();

            // Stroking the filled triangle with the same colour rounds its tips and lets the outline grow with width.
            float grow = width / forward.magnitude * 0.5f;
            painter.fillColor = color;
            painter.BeginPath();
            painter.MoveTo(head + forward * (0.3f + grow));
            painter.LineTo(head - forward * (0.06f + grow * 0.5f) + side * (0.2f + grow));
            painter.LineTo(head - forward * (0.06f + grow * 0.5f) - side * (0.2f + grow));
            painter.ClosePath();
            painter.Fill();
        }

        private void DrawExitPath(Painter2D painter, Arrow arrow, float size)
        {
            Cell last = arrow.Head;
            while (_board.Level.Contains(last))
            {
                last = last.Step(arrow.Exit);
            }
            painter.strokeColor = new Color(Highlight.r, Highlight.g, Highlight.b, 0.35f);
            painter.lineWidth = size * 0.12f;
            painter.BeginPath();
            painter.MoveTo(ToPanel(arrow.Head));
            painter.LineTo(ToPanel(last));
            painter.Stroke();
        }

        private float CellSize() =>
            Mathf.Max(4f, Mathf.Min((contentRect.width - 2 * Padding) / _board.Level.Width,
                (contentRect.height - 2 * Padding) / _board.Level.Height));

        /// <summary>Panel Y grows down and board Y grows up.</summary>
        private Vector2 ToPanel(Cell cell)
        {
            float size = CellSize();
            return contentRect.center + new Vector2(cell.X + 0.5f - _board.Level.Width * 0.5f,
                _board.Level.Height * 0.5f - cell.Y - 0.5f) * size;
        }
    }
}
