using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace ArrowEscape.Editor
{
    /// <summary>Player builds, from the menu or from the command line with -executeMethod.</summary>
    public static class PlayerBuilds
    {
        private static readonly string[] Scenes = { "Assets/ArrowEscape/Scenes/Main.unity" };

        [MenuItem("Tools/Arrow Escape/Build macOS")]
        public static void MacOS() => Build(BuildTarget.StandaloneOSX, "Builds/ArrowEscape.app");

        /// <summary>The same game plus the scripted player from Tests/Smoke, which no other build contains.</summary>
        public static void MacOSSmoke() => Build(BuildTarget.StandaloneOSX, "Builds/ArrowEscapeSmoke.app", "ARROW_SMOKE");

        [MenuItem("Tools/Arrow Escape/Build Android APK")]
        public static void Android() => BuildAndroid("Builds/ArrowEscape.apk");

        public static void AndroidSmoke() => BuildAndroid("Builds/ArrowEscapeSmoke.apk", "ARROW_SMOKE");

        /// <summary>
        /// Portrait page from Assets/WebGLTemplates/ArrowEscape. Gzip with the decompression fallback, because static
        /// hosts such as GitHub Pages do not send the Content-Encoding header Unity's compressed files need.
        /// </summary>
        [MenuItem("Tools/Arrow Escape/Build Web")]
        public static void Web()
        {
            PlayerSettings.WebGL.template = "PROJECT:ArrowEscape";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            Build(BuildTarget.WebGL, "Builds/Web");
        }

        private static void BuildAndroid(string path, params string[] defines)
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;
            Build(BuildTarget.Android, path, defines);
        }

        private static void Build(BuildTarget target, string path, params string[] defines)
        {
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                target = target,
                locationPathName = path,
                extraScriptingDefines = defines
            });
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException("The " + target + " build failed.");
            }
            Console.WriteLine("Built " + path + ", " + report.summary.totalSize / (1024 * 1024) + " MB");
        }
    }
}
