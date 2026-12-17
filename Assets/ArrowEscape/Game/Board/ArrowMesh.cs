using System.Collections.Generic;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>
    /// Writes one arrow into a mesh: a ribbon along the path and a quad for the head. The vertices carry the position
    /// inside the shape, and the shader cuts the exact outline from that, so edges stay sharp at every zoom.
    /// </summary>
    public static class ArrowMesh
    {
        /// <summary>Distance from the centre of the head cell to the tip.</summary>
        public const float HeadTip = 0.45f;
        public const float HalfWidth = 0.18f;

        // These match the shape in Arrow.shader. Padding leaves room for the blended edge.
        private const float HeadBack = 0.17f;
        private const float HeadHalfWidth = 0.40f;
        private const float Padding = 0.06f;

        private const float LipHeight = 0.075f;
        private const float LipShade = 0.68f;
        private const float OutlineWidth = 0.13f;
        private static readonly Color32 OutlineColor = new Color32(0x1B, 0x2A, 0x4E, 0xFF);

        private static readonly List<Vector3> Vertices = new List<Vector3>();
        private static readonly List<Vector4> Shape = new List<Vector4>();
        private static readonly List<Color32> Colors = new List<Color32>();
        private static readonly List<int> Triangles = new List<int>();

        /// <summary>Draws the part of the path between two distances, with the head at the far one.</summary>
        public static void Build(Mesh mesh, ArrowPath path, float tail, float head, Color color, bool outlined)
        {
            Vertices.Clear();
            Shape.Clear();
            Colors.Clear();
            Triangles.Clear();

            Color shade = color * LipShade;
            shade.a = color.a;
            if (outlined)
            {
                AddLayer(path, tail, head, Vector3.down * (LipHeight / 2f), OutlineColor, OutlineWidth);
            }
            AddLayer(path, tail, head, Vector3.down * LipHeight, shade, 0f);
            AddLayer(path, tail, head, Vector3.zero, color, 0f);

            mesh.Clear();
            mesh.SetVertices(Vertices);
            mesh.SetUVs(0, Shape);
            mesh.SetColors(Colors);
            mesh.SetTriangles(Triangles, 0);
        }

        private static void AddLayer(ArrowPath path, float tail, float head, Vector3 offset, Color32 color, float grow)
        {
            PathPoint start = path.At(tail);
            AddRib(start, HalfWidth + Padding + grow, offset, color, grow);
            AddRib(start, 0f, offset, color, grow);
            JoinLastRibs();
            for (int i = 0; i < path.Points.Count; i++)
            {
                PathPoint point = path.Points[i];
                if (point.Distance <= tail || point.Distance >= head)
                {
                    continue;
                }
                AddRib(point, 0f, offset, color, grow);
                JoinLastRibs();
            }
            PathPoint end = path.At(head);
            AddRib(end, 0f, offset, color, grow);
            JoinLastRibs();
            AddHead(end, offset, color, grow);
        }

        private static void AddRib(PathPoint point, float behind, Vector3 offset, Color32 color, float grow)
        {
            float half = HalfWidth + Padding + grow;
            Vector2 side = new Vector2(-point.Forward.y, point.Forward.x);
            Vector2 centre = point.Position - point.Forward * behind;
            AddVertex(centre - side * half, offset, new Vector4(-half, -behind, 0f, grow), color);
            AddVertex(centre + side * half, offset, new Vector4(half, -behind, 0f, grow), color);
        }

        private static void AddHead(PathPoint point, Vector3 offset, Color32 color, float grow)
        {
            float half = HeadHalfWidth + Padding + grow;
            float behind = HeadBack + Padding + grow;
            float ahead = HeadTip + Padding + grow;
            Vector2 side = new Vector2(-point.Forward.y, point.Forward.x) * half;
            Vector2 back = point.Position - point.Forward * behind;
            Vector2 front = point.Position + point.Forward * ahead;
            AddVertex(back - side, offset, new Vector4(-half, -behind, 1f, grow), color);
            AddVertex(back + side, offset, new Vector4(half, -behind, 1f, grow), color);
            AddVertex(front - side, offset, new Vector4(-half, ahead, 1f, grow), color);
            AddVertex(front + side, offset, new Vector4(half, ahead, 1f, grow), color);
            JoinLastRibs();
        }

        private static void AddVertex(Vector2 position, Vector3 offset, Vector4 shape, Color32 color)
        {
            Vertices.Add((Vector3)position + offset);
            Shape.Add(shape);
            Colors.Add(color);
        }

        private static void JoinLastRibs()
        {
            int i = Vertices.Count - 4;
            Triangles.Add(i);
            Triangles.Add(i + 2);
            Triangles.Add(i + 1);
            Triangles.Add(i + 1);
            Triangles.Add(i + 2);
            Triangles.Add(i + 3);
        }
    }
}
