using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Granny3.Multiplayer
{
    /// <summary>
    /// Manages in-game multiplayer match state, player spawning (up to 5 players),
    /// and graceful disconnect handling.
    /// </summary>
    public class NetworkGameManager : NetworkBehaviour
    {
        public static NetworkGameManager Instance { get; private set; }

        [SerializeField] private Transform[] spawnPoints;
        private readonly Dictionary<ulong, int> _clientSpawnIndices = new Dictionary<ulong, int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (IsServer && NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
            }
            base.OnNetworkDespawn();
        }

        private void OnClientConnected(ulong clientId)
        {
            int index = _clientSpawnIndices.Count;
            _clientSpawnIndices[clientId] = index;

            if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client) && client.PlayerObject != null)
            {
                Vector3 spawnPos = GetSpawnPosition(index);
                client.PlayerObject.transform.position = spawnPos;
            }
        }

        private void OnClientDisconnected(ulong clientId)
        {
            _clientSpawnIndices.Remove(clientId);
            if (!IsServer && clientId == NetworkManager.ServerClientId)
            {
                ReturnToMenu();
            }
        }

        public Vector3 GetSpawnPosition(int index)
        {
            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                Transform t = spawnPoints[index % spawnPoints.Length];
                if (t != null) return t.position;
            }
            return new Vector3(index * 1.5f, 1.0f, 0f);
        }

        public async void ReturnToMenu()
        {
            if (MultiplayerManager.Instance != null)
            {
                await MultiplayerManager.Instance.LeaveLobbyAsync();
            }
            SceneManager.LoadScene(MultiplayerManager.MenuSceneName);
        }
    }
}
