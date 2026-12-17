using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Keeps this rectangle inside the part of the screen that has no notch, camera hole or home bar.</summary>
    public sealed class SafeArea : MonoBehaviour
    {
        private Rect _applied;

        private void OnEnable() => Apply();

        private void Update()
        {
            if (Screen.safeArea != _applied)
            {
                Apply();
            }
        }

        private void Apply()
        {
            _applied = Screen.safeArea;
            var screen = new Vector2(Screen.width, Screen.height);
            var rect = (RectTransform)transform;
            rect.anchorMin = _applied.min / screen;
            rect.anchorMax = _applied.max / screen;
        }
    }
}
