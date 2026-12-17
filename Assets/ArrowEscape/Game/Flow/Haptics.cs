using UnityEngine;

namespace ArrowEscape.Game
{
    public static class Haptics
    {
        /// <summary>A short tick. It goes through the view, so it needs no permission and follows the player's own system setting.</summary>
        public static void Tick()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            const int virtualKey = 1; // HapticFeedbackConstants.VIRTUAL_KEY
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                {
                    using (activity)
                    using (AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow"))
                    using (AndroidJavaObject view = window.Call<AndroidJavaObject>("getDecorView"))
                        view.Call<bool>("performHapticFeedback", virtualKey);
                }));
            }
#endif
        }
    }
}
