using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Keeps this rectangle inside the part of the screen that has no notch, camera hole or home bar.</summary>
    public sealed class SafeArea : MonoBehaviour
    {
        Rect applied;

        void OnEnable() => Apply();

        void Update()
        {
            if (Screen.safeArea != applied)
                Apply();
        }

        void Apply()
        {
            applied = Screen.safeArea;
            var screen = new Vector2(Screen.width, Screen.height);
            var rect = (RectTransform)transform;
            rect.anchorMin = applied.min / screen;
            rect.anchorMax = applied.max / screen;
        }
    }
}
