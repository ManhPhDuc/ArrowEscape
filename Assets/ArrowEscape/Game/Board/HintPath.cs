using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>The moving chevrons between a hinted arrow and the edge of the board.</summary>
    public sealed class HintPath : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int LengthId = Shader.PropertyToID("_Length");

        [SerializeField] private MeshRenderer line;

        public void Show(Arrow arrow, float length)
        {
            Vector2 head = new Vector2(arrow.Head.X, arrow.Head.Y);
            Cell ahead = arrow.Head.Step(arrow.Exit);
            Vector2 forward = new Vector2(ahead.X, ahead.Y) - head;
            transform.localPosition = head + forward * (ArrowMesh.HeadTip + length / 2f);
            transform.localRotation = Quaternion.FromToRotation(Vector3.up, forward);
            transform.localScale = new Vector3(1f, length, 1f);

            var properties = new MaterialPropertyBlock();
            properties.SetColor(ColorId, Palette.For(arrow.Exit));
            properties.SetFloat(LengthId, length);
            line.SetPropertyBlock(properties);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
