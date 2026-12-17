using System;
using ArrowEscape.Core;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ArrowEscape.Editor
{
    /// <summary>
    /// Plays one level in Play Mode. The level travels in SessionState because static fields are lost when Play Mode
    /// reloads scripts. Leaving Play Mode clears it, so the normal Play button still starts the campaign.
    /// </summary>
    internal static class LevelLabPlayMode
    {
        /// <summary>GameFlow reads the same key.</summary>
        private const string LevelKey = "ArrowEscape.LevelLab.Json";
        private const string ScenePath = "Assets/ArrowEscape/Scenes/Main.unity";

        public static void Play(Level level)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                throw new InvalidOperationException("Leave Play Mode first.");
            }
            SessionState.SetString(LevelKey, LevelJson.Write(level));
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        private static void ClearAfterPlaying()
        {
            EditorApplication.playModeStateChanged += change =>
            {
                if (change == PlayModeStateChange.EnteredEditMode)
                {
                    SessionState.EraseString(LevelKey);
                    EditorSceneManager.playModeStartScene = null;
                }
            };
        }
    }
}
