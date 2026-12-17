using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Converts physical size to pixels, so touch tolerances feel the same on every screen. One dp is 1/160 inch.</summary>
    public static class ScreenDensity
    {
        private const float FallbackDpi = 160f;

        public static float ToPixels(float dp) => dp * (Screen.dpi > 0f ? Screen.dpi : FallbackDpi) / 160f;
    }
}
