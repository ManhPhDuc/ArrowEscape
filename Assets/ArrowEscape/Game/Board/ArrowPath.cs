using System.Collections.Generic;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>A point on the centre line of an arrow.</summary>
    public readonly struct PathPoint
    {
        public readonly Vector2 Position;
        public readonly Vector2 Forward;
        public readonly float Distance;

        public PathPoint(Vector2 position, Vector2 forward, float distance)
        {
            Position = position;
            Forward = forward;
            Distance = distance;
        }
    }

    /// <summary>
    /// Centre line of an arrow from tail to head in cell units, with rounded corners, measured by distance.
    /// Past the head it goes straight on, so a leaving arrow is just a window that slides along this line.
    /// </summary>
    public sealed class ArrowPath
    {
        private const float CornerRadius = 0.3f;
        private const int CornerSteps = 10;

        private readonly List<PathPoint> _points = new List<PathPoint>();

        public IReadOnlyList<PathPoint> Points => _points;
        public float Length => _points[_points.Count - 1].Distance;

        public ArrowPath(Arrow arrow)
        {
            int last = arrow.Length - 1;
            Vector2 CellAt(int fromTail)
            {
                Cell cell = arrow.Cells[last - fromTail];
                return new Vector2(cell.X, cell.Y);
            }
            Vector2 forward = CellAt(1) - CellAt(0);
            _points.Add(new PathPoint(CellAt(0), forward, 0f));
            for (int i = 1; i < last; i++)
            {
                Vector2 next = CellAt(i + 1) - CellAt(i);
                if (next != forward)
                {
                    AddCorner(CellAt(i), forward, next);
                }
                forward = next;
            }
            AddStraight(CellAt(last), forward);
        }

        public PathPoint At(float distance)
        {
            int i = _points.Count - 1;
            while (i > 0 && _points[i].Distance > distance)
            {
                i--;
            }
            PathPoint a = _points[i];
            if (i == _points.Count - 1 || a.Distance >= distance)
            {
                return new PathPoint(a.Position + a.Forward * (distance - a.Distance), a.Forward, distance);
            }
            PathPoint b = _points[i + 1];
            float t = (distance - a.Distance) / (b.Distance - a.Distance);
            return new PathPoint(Vector2.Lerp(a.Position, b.Position, t), Vector2.Lerp(a.Forward, b.Forward, t).normalized, distance);
        }

        private void AddStraight(Vector2 to, Vector2 forward)
        {
            PathPoint from = _points[_points.Count - 1];
            _points.Add(new PathPoint(to, forward, from.Distance + Vector2.Distance(from.Position, to)));
        }

        private void AddCorner(Vector2 corner, Vector2 from, Vector2 to)
        {
            AddStraight(corner - from * CornerRadius, from);
            float start = Length;
            Vector2 centre = corner + (to - from) * CornerRadius;
            for (int i = 1; i <= CornerSteps; i++)
            {
                float angle = Mathf.PI / 2f * i / CornerSteps;
                float sin = Mathf.Sin(angle);
                float cos = Mathf.Cos(angle);
                _points.Add(new PathPoint(
                    centre + (from * sin - to * cos) * CornerRadius,
                    from * cos + to * sin,
                    start + angle * CornerRadius));
            }
        }
    }
}
