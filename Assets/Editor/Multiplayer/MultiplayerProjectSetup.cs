using System.IO;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Granny3.Multiplayer.Editor
{
    public static class MultiplayerProjectSetup
    {
        [MenuItem("Granny3/Multiplayer/Setup Project & Android Settings")]
        public static void SetupProject()
        {
            ConfigureAndroidPlayerSettings();
            SetupMenuScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[MultiplayerProjectSetup] Project setup completed successfully.");
        }

        public static void ConfigureAndroidPlayerSettings()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.granny3.evolved.multiplayer");
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.forceInternetPermission = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        }

        private static void SetupMenuScene()
        {
            string menuPath = "Assets/Scenes/Menu.unity";
            if (!File.Exists(menuPath)) return;

            Scene scene = EditorSceneManager.OpenScene(menuPath, OpenSceneMode.Single);

            if (Object.FindFirstObjectByType<NetworkManager>() == null)
            {
                GameObject nmObj = new GameObject("NetworkManager");
                var nm = nmObj.AddComponent<NetworkManager>();
                var utp = nmObj.AddComponent<UnityTransport>();
                nm.NetworkConfig = new NetworkConfig
                {
                    NetworkTransport = utp
                };
            }

            if (Object.FindFirstObjectByType<MultiplayerManager>() == null)
            {
                GameObject mmObj = new GameObject("MultiplayerManager");
                mmObj.AddComponent<MultiplayerManager>();
            }

            if (Object.FindFirstObjectByType<UI.MainMenuController>() == null)
            {
                GameObject uiObj = new GameObject("MainMenuController");
                uiObj.AddComponent<UI.MainMenuController>();
            }

            EditorSceneManager.SaveScene(scene);
        }
    }
}
