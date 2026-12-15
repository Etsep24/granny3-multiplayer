using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Granny3.Multiplayer.Editor
{
    public static class AndroidBuildPipeline
    {
        [MenuItem("Granny3/Build/Build Android APK")]
        public static void BuildAndroidAPK()
        {
            MultiplayerProjectSetup.SetupProject();

            string outputDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Download");
            if (!Directory.Exists(outputDir))
                outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Builds");

            Directory.CreateDirectory(outputDir);
            string apkPath = Path.Combine(outputDir, "GrannyMultiplayer.apk");

            string[] scenes = new[]
            {
                "Assets/Scenes/Menu.unity",
                "Assets/Scenes/Scene.unity"
            };

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[AndroidBuildPipeline] APK built successfully: {apkPath} ({report.summary.totalSize} bytes)");
            }
            else
            {
                Debug.LogError($"[AndroidBuildPipeline] APK build failed: {report.summary.result}");
                if (Application.isBatchMode)
                    EditorApplication.Exit(1);
            }
        }
    }
}
