using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Granny3.Multiplayer;

public static class NetworkRuntimeSetup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateNetworkRuntime()
    {
        if (NetworkManager.Singleton != null)
            return;

        GameObject root = new GameObject("NEX_Online_Network");

        var transport = root.AddComponent<UnityTransport>();
        var manager = root.AddComponent<NetworkManager>();

        manager.NetworkConfig = new NetworkConfig
        {
            NetworkTransport = transport,
            EnableSceneManagement = true,
            PlayerPrefab = null
        };

        root.AddComponent<MultiplayerManager>();

        Object.DontDestroyOnLoad(root);

        Debug.Log("[NEX-MP] Network runtime created.");
    }
}
