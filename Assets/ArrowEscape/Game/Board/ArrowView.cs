using System;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Draws one arrow and plays its movements. The mesh is rebuilt only while the arrow moves or changes colour.</summary>
    public sealed class ArrowView : MonoBehaviour
    {
        const float LeaveSpeed = 5f;
        const float LeaveAcceleration = 70f;
        const float ReachShare = 0.3f;

        [SerializeField] MeshFilter filter;

        Mesh mesh;
        ArrowPath path;
        Color color;
        bool hinted;
        Coroutine motion;

        public void Init(Arrow arrow)
        {
            name = "Arrow " + arrow.Id;
            path = new ArrowPath(arrow);
            color = Palette.For(arrow.Exit);
            mesh = new Mesh { name = name };
            mesh.MarkDynamic();
            filter.sharedMesh = mesh;
        }

        void OnDestroy() => Destroy(mesh);

        /// <summary>Grows from the tail to the head.</summary>
        public void Appear(float delay, float seconds)
        {
            Play(seconds, t =>
            {
                if (t > 0f)
                    Draw(0f, path.Length * Tween.EaseOut(t), color);
            }, null, delay);
        }

        /// <summary>Slides out along its own path until the tail is also past the edge, then removes itself.</summary>
        public void Leave(float headToEdge)
        {
            float travel = headToEdge + path.Length;
            float seconds = (Mathf.Sqrt(LeaveSpeed * LeaveSpeed + 2f * LeaveAcceleration * travel) - LeaveSpeed) / LeaveAcceleration;
            hinted = false;
            Play(seconds, t =>
            {
                float time = t * seconds;
                Slide(LeaveSpeed * time + 0.5f * LeaveAcceleration * time * time, color);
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
                    Slide(reach * Tween.EaseIn(t / ReachShare), color);
                    return;
                }
                if (!touched)
                {
                    touched = true;
                    onContact();
                }
                float back = (t - ReachShare) / (1f - ReachShare);
                Slide(reach * (1f - Tween.EaseOut(back)), Color.Lerp(Palette.Alert, color, back * back));
            });
        }

        public void SetHinted(bool value)
        {
            hinted = value;
            if (motion == null)
                Slide(0f, color);
        }

        void Play(float seconds, Action<float> step, Action done = null, float delay = 0f)
        {
            if (motion != null)
                StopCoroutine(motion);
            motion = Tween.Run(this, seconds, step, () =>
            {
                motion = null;
                done?.Invoke();
            }, delay);
        }

        void Slide(float shift, Color tint) => Draw(shift, path.Length + shift, tint);

        void Draw(float tail, float head, Color tint) => ArrowMesh.Build(mesh, path, tail, head, tint, hinted);
    }
}
