using System;
using System.Collections;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Runs a function with a value that goes from 0 to 1. Enough for every animation in the game.</summary>
    public static class Tween
    {
        public static Coroutine Run(MonoBehaviour host, float seconds, Action<float> step, Action done = null, float delay = 0f) =>
            host.StartCoroutine(Play(seconds, step, done, delay));

        private static IEnumerator Play(float seconds, Action<float> step, Action done, float delay)
        {
            // Subtracting the overshoot keeps staggered animations in step with each other at any frame rate.
            float time = -delay;
            step(0f);
            while (time < seconds)
            {
                yield return null;
                time += Time.deltaTime;
                if (time > 0f)
                {
                    step(Mathf.Min(1f, time / seconds));
                }
            }
            done?.Invoke();
        }

        public static float EaseIn(float t) => t * t;
        public static float EaseOut(float t) => 1f - (1f - t) * (1f - t) * (1f - t);
        public static float EaseInOut(float t) => t * t * (3f - 2f * t);

        /// <summary>Overshoots the target a little, then settles.</summary>
        public static float Pop(float t)
        {
            const float overshoot = 1.7f;
            float u = t - 1f;
            return 1f + u * u * ((overshoot + 1f) * u + overshoot);
        }
    }
}
