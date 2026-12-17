using UnityEngine;
using UnityEngine.UI;

namespace ArrowEscape.Game
{
    /// <summary>One heart of the HUD. It is drawn as two filled halves over an empty heart, so it can break down the middle.</summary>
    public sealed class HeartIcon : MonoBehaviour
    {
        private const float BreakSeconds = 0.75f;
        private const float SwellShare = 0.3f;

        [SerializeField] private Image leftHalf;
        [SerializeField] private Image rightHalf;

        public void Set(bool isFull)
        {
            StopAllCoroutines();
            leftHalf.enabled = isFull;
            rightHalf.enabled = isFull;
            MoveHalves(1f, 0f);
        }

        public void Break()
        {
            Set(true);
            Tween.Run(this, BreakSeconds, t =>
            {
                float swell = 1f + 0.4f * Mathf.Sin(Mathf.Min(1f, t / SwellShare) * Mathf.PI * 0.75f);
                MoveHalves(swell, Mathf.Max(0f, t - SwellShare) / (1f - SwellShare));
            }, () => Set(false));
        }

        /// <summary>Fall goes from 0, a whole heart, to 1, two halves that have tipped over, dropped and faded.</summary>
        private void MoveHalves(float scale, float fall)
        {
            MoveHalf(leftHalf, -1f, scale, fall);
            MoveHalf(rightHalf, 1f, scale, fall);
        }

        private static void MoveHalf(Image half, float side, float scale, float fall)
        {
            RectTransform rect = half.rectTransform;
            rect.localScale = Vector3.one * scale;
            rect.anchoredPosition = new Vector2(side * 30f * fall, -80f * fall * fall);
            rect.localRotation = Quaternion.Euler(0f, 0f, -side * 40f * fall);
            half.color = new Color(1f, 1f, 1f, 1f - fall * fall);
        }
    }
}
