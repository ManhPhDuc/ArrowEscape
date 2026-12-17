using System.Collections.Generic;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>One burst of paper. The mesh never changes: the shader moves the pieces from their launch speed and age.</summary>
    public sealed class Confetti : MonoBehaviour
    {
        private const int Pieces = 130;
        private const float Seconds = 2.6f;
        private static readonly int AgeId = Shader.PropertyToID("_Age");

        [SerializeField] private MeshFilter filter;
        [SerializeField] private MeshRenderer pieces;

        private Mesh _mesh;
        private MaterialPropertyBlock _properties;

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _mesh = BuildMesh();
            filter.sharedMesh = _mesh;
            pieces.enabled = false;
        }

        private void OnDestroy() => Destroy(_mesh);

        /// <summary>The burst is sized for a view this many world units high.</summary>
        public void Burst(Vector2 position, float viewHeight)
        {
            transform.position = position;
            transform.localScale = Vector3.one * viewHeight;
            pieces.enabled = true;
            Tween.Run(this, Seconds, t =>
            {
                _properties.SetFloat(AgeId, t * Seconds);
                pieces.SetPropertyBlock(_properties);
            }, () => pieces.enabled = false);
        }

        private static Mesh BuildMesh()
        {
            var corners = new List<Vector3>();
            var launches = new List<Vector4>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            for (int i = 0; i < Pieces; i++)
            {
                Vector2 speed = Random.insideUnitCircle * 1.15f + Vector2.up * 0.75f;
                var launch = new Vector4(speed.x, speed.y, Random.Range(-7f, 7f), Random.Range(1.6f, Seconds));
                Vector2 half = new Vector2(Random.Range(0.004f, 0.007f), Random.Range(0.006f, 0.010f));
                Color color = Palette.For((Direction)(i % 4));
                int first = corners.Count;
                for (int corner = 0; corner < 4; corner++)
                {
                    corners.Add(new Vector3(corner % 2 == 0 ? -half.x : half.x, corner < 2 ? -half.y : half.y));
                    launches.Add(launch);
                    colors.Add(color);
                }
                triangles.AddRange(new[] { first, first + 2, first + 1, first + 1, first + 2, first + 3 });
            }
            var mesh = new Mesh { name = "Confetti" };
            mesh.SetVertices(corners);
            mesh.SetUVs(0, launches);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10f); // the shader moves pieces far from where the mesh has them
            return mesh;
        }
    }
}
