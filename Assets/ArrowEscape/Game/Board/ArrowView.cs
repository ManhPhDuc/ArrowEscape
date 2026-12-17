using System;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Draws one arrow and plays its movements. The mesh is rebuilt only while the arrow moves or changes colour.</summary>
    public sealed class ArrowView : MonoBehaviour
    {
        private const float LeaveSpeed = 5f;
        private const float LeaveAcceleration = 70f;
        private const float ReachShare = 0.3f;

        [SerializeField] private MeshFilter filter;

        private Mesh _mesh;
        private ArrowPath _path;
        private Color _color;
        private bool _hinted;
        private Coroutine _motion;

        public void Init(Arrow arrow)
        {
            name = "Arrow " + arrow.Id;
            _path = new ArrowPath(arrow);
            _color = Palette.For(arrow.Exit);
            _mesh = new Mesh { name = name };
            _mesh.MarkDynamic();
            filter.sharedMesh = _mesh;
        }

        private void OnDestroy() => Destroy(_mesh);

        /// <summary>Grows from the tail to the head.</summary>
        public void Appear(float delay, float seconds)
        {
            Play(seconds, t =>
            {
                if (t > 0f)
                {
                    Draw(0f, _path.Length * Tween.EaseOut(t), _color);
                }
            }, null, delay);
        }

        /// <summary>Slides out along its own path until the tail is also past the edge, then removes itself.</summary>
        public void Leave(float headToEdge)
        {
            float travel = headToEdge + _path.Length;
            float seconds = (Mathf.Sqrt(LeaveSpeed * LeaveSpeed + 2f * LeaveAcceleration * travel) - LeaveSpeed) / LeaveAcceleration;
            _hinted = false;
            Play(seconds, t =>
            {
                float time = t * seconds;
                Slide(LeaveSpeed * time + 0.5f * LeaveAcceleration * time * time, _color);
            }, () => Destroy(gameObject));
        }

        /// <summary>Slides forward until it touches the obstacle, then springs back, all within the recoil time of the rules.</summary>
        public void Bounce(float reach, Action onContact)
        {
            bool touched = false;
            Play(GameRules.RecoilMs / 1000f, t =>
            {
                if (t < ReachShare)
                {
                    Slide(reach * Tween.EaseIn(t / ReachShare), _color);
                    return;
                }
                if (!touched)
                {
                    touched = true;
                    onContact();
                }
                float back = (t - ReachShare) / (1f - ReachShare);
                Slide(reach * (1f - Tween.EaseOut(back)), Color.Lerp(Palette.Alert, _color, back * back));
            });
        }

        public void SetHinted(bool value)
        {
            _hinted = value;
            if (_motion == null)
            {
                Slide(0f, _color);
            }
        }

        private void Play(float seconds, Action<float> step, Action done = null, float delay = 0f)
        {
            if (_motion != null)
            {
                StopCoroutine(_motion);
            }
            _motion = Tween.Run(this, seconds, step, () =>
            {
                _motion = null;
                done?.Invoke();
            }, delay);
        }

        private void Slide(float shift, Color tint) => Draw(shift, _path.Length + shift, tint);

        private void Draw(float tail, float head, Color tint) => ArrowMesh.Build(_mesh, _path, tail, head, tint, _hinted);
    }
}
