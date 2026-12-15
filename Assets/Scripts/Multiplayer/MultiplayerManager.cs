using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Granny3.Multiplayer
{
    /// <summary>
    /// Central manager for Unity Authentication, Lobby (up to 5 players), Relay, and Netcode for GameObjects.
    /// Persists across scenes.
    /// </summary>
    public class MultiplayerManager : MonoBehaviour
    {
        public const int MaxPlayers = 5;
        public const string GameSceneName = "Scene";
        public const string MenuSceneName = "Menu";

        private const string KeyRelayJoinCode = "RelayJoinCode";
        private const string KeyPlayerName = "PlayerName";
        private const string KeyPlayerReady = "PlayerReady";

        public static MultiplayerManager Instance { get; private set; }

        public MultiplayerConnectionState ConnectionState { get; private set; } = MultiplayerConnectionState.Disconnected;
        public Lobby CurrentLobby { get; private set; }
        public string LocalPlayerId => AuthenticationService.Instance != null && AuthenticationService.Instance.IsSignedIn
            ? AuthenticationService.Instance.PlayerId
            : string.Empty;
        public string LocalPlayerName { get; set; } = "Oyuncu";
        public bool IsLobbyHost => CurrentLobby != null && CurrentLobby.HostId == LocalPlayerId;

        public event Action<MultiplayerConnectionState, string> OnConnectionStateChanged;
        public event Action<Lobby> OnLobbyUpdated;
        public event Action OnLobbyLeft;
        public event Action<string> OnErrorOccurred;

        private float _heartbeatTimer;
        private float _pollTimer;
        private bool _isConnectingToRelay;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (PlayerPrefs.HasKey("MultiplayerPlayerName"))
                LocalPlayerName = PlayerPrefs.GetString("MultiplayerPlayerName");
            else
                LocalPlayerName = $"Oyuncu_{UnityEngine.Random.Range(100, 999)}";
        }

        private void Update()
        {
            HandleLobbyHeartbeat();
            HandleLobbyPolling();
        }

        private void SetState(MultiplayerConnectionState state, string statusMessage = "")
        {
            ConnectionState = state;
            OnConnectionStateChanged?.Invoke(state, statusMessage);
        }

        private void ReportError(string message)
        {
            Debug.LogError($"[MultiplayerManager] {message}");
            SetState(MultiplayerConnectionState.Error, message);
            OnErrorOccurred?.Invoke(message);
        }

        public async Task<bool> InitializeServicesAsync()
        {
            if (UnityServices.State == ServicesInitializationState.Initialized && AuthenticationService.Instance.IsSignedIn)
            {
                SetState(MultiplayerConnectionState.Ready, "Bağlantı hazır.");
                return true;
            }

            try
            {
                SetState(MultiplayerConnectionState.Initializing, "Unity servisleri başlatılıyor...");
                if (UnityServices.State != ServicesInitializationState.Initialized)
                {
                    await UnityServices.InitializeAsync();
                }

                SetState(MultiplayerConnectionState.Authenticating, "Kimlik doğrulanıyor...");
                if (!AuthenticationService.Instance.IsSignedIn)
                {
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();
                }

                SetState(MultiplayerConnectionState.Ready, "Çevrimiçi hizmetlere bağlandı.");
                return true;
            }
            catch (Exception ex)
            {
                ReportError($"Servis başlatma hatası: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CreateLobbyAsync(string lobbyName, bool isPrivate)
        {
            if (!await InitializeServicesAsync()) return false;

            try
            {
                SetState(MultiplayerConnectionState.CreatingLobby, "Oda oluşturuluyor...");

                var options = new CreateLobbyOptions
                {
                    IsPrivate = isPrivate,
                    Player = CreateLocalPlayerData(false),
                    Data = new Dictionary<string, DataObject>
                    {
                        { KeyRelayJoinCode, new DataObject(DataObject.VisibilityOptions.Member, string.Empty) }
                    }
                };

                string safeName = string.IsNullOrWhiteSpace(lobbyName) ? $"{LocalPlayerName}'in Odası" : lobbyName.Trim();
                CurrentLobby = await LobbyService.Instance.CreateLobbyAsync(safeName, MaxPlayers, options);

                SetState(MultiplayerConnectionState.InLobby, $"Oda oluşturuldu: {CurrentLobby.LobbyCode}");
                OnLobbyUpdated?.Invoke(CurrentLobby);
                return true;
            }
            catch (Exception ex)
            {
                ReportError($"Oda oluşturulamadı: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> JoinLobbyByCodeAsync(string lobbyCode)
        {
            if (!await InitializeServicesAsync()) return false;
            if (string.IsNullOrWhiteSpace(lobbyCode))
            {
                ReportError("Lütfen geçerli bir oda kodu girin.");
                return false;
            }

            try
            {
                SetState(MultiplayerConnectionState.JoiningLobby, "Odaya katılınıyor...");
                var options = new JoinLobbyByCodeOptions { Player = CreateLocalPlayerData(false) };
                CurrentLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyCode.Trim().ToUpperInvariant(), options);

                SetState(MultiplayerConnectionState.InLobby, "Odaya katılındı.");
                OnLobbyUpdated?.Invoke(CurrentLobby);
                return true;
            }
            catch (Exception ex)
            {
                ReportError($"Odaya katılınamadı: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> JoinLobbyByIdAsync(string lobbyId)
        {
            if (!await InitializeServicesAsync()) return false;

            try
            {
                SetState(MultiplayerConnectionState.JoiningLobby, "Odaya katılınıyor...");
                var options = new JoinLobbyByIdOptions { Player = CreateLocalPlayerData(false) };
                CurrentLobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobbyId, options);

                SetState(MultiplayerConnectionState.InLobby, "Odaya katılındı.");
                OnLobbyUpdated?.Invoke(CurrentLobby);
                return true;
            }
            catch (Exception ex)
            {
                ReportError($"Odaya katılınamadı: {ex.Message}");
                return false;
            }
        }

        public async Task<List<LobbySummaryInfo>> QueryPublicLobbiesAsync()
        {
            var result = new List<LobbySummaryInfo>();
            if (!await InitializeServicesAsync()) return result;

            try
            {
                var queryOptions = new QueryLobbiesOptions
                {
                    Count = 20,
                    Filters = new List<QueryFilter>
                    {
                        new QueryFilter(QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT)
                    }
                };

                QueryResponse response = await LobbyService.Instance.QueryLobbiesAsync(queryOptions);
                foreach (var lobby in response.Results)
                {
                    result.Add(new LobbySummaryInfo
                    {
                        LobbyId = lobby.Id,
                        LobbyName = lobby.Name,
                        LobbyCode = lobby.LobbyCode,
                        CurrentPlayers = lobby.Players.Count,
                        MaxPlayers = lobby.MaxPlayers,
                        IsPrivate = lobby.IsPrivate
                    });
                }
            }
            catch (Exception ex)
            {
                ReportError($"Odalar listelenemedi: {ex.Message}");
            }

            return result;
        }

        public async Task ToggleReadyAsync(bool isReady)
        {
            if (CurrentLobby == null) return;
            try
            {
                var options = new UpdatePlayerOptions
                {
                    Data = new Dictionary<string, PlayerDataObject>
                    {
                        { KeyPlayerReady, new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, isReady ? "1" : "0") }
                    }
                };
                CurrentLobby = await LobbyService.Instance.UpdatePlayerAsync(CurrentLobby.Id, LocalPlayerId, options);
                OnLobbyUpdated?.Invoke(CurrentLobby);
            }
            catch (Exception ex)
            {
                ReportError($"Hazır durumu güncellenemedi: {ex.Message}");
            }
        }

        public async Task KickPlayerAsync(string playerId)
        {
            if (!IsLobbyHost || CurrentLobby == null || playerId == LocalPlayerId) return;
            try
            {
                await LobbyService.Instance.RemovePlayerAsync(CurrentLobby.Id, playerId);
                CurrentLobby = await LobbyService.Instance.GetLobbyAsync(CurrentLobby.Id);
                OnLobbyUpdated?.Invoke(CurrentLobby);
            }
            catch (Exception ex)
            {
                ReportError($"Oyuncu çıkarılamadı: {ex.Message}");
            }
        }

        public async Task LeaveLobbyAsync()
        {
            if (CurrentLobby == null) return;
            try
            {
                string lobbyId = CurrentLobby.Id;
                CurrentLobby = null;
                await LobbyService.Instance.RemovePlayerAsync(lobbyId, LocalPlayerId);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[MultiplayerManager] LeaveLobby warning: {ex.Message}");
            }
            finally
            {
                CurrentLobby = null;
                if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
                {
                    NetworkManager.Singleton.Shutdown();
                }
                SetState(MultiplayerConnectionState.Ready, "Odadan ayrılındı.");
                OnLobbyLeft?.Invoke();
            }
        }

        public async Task StartGameAsHostAsync()
        {
            if (!IsLobbyHost || CurrentLobby == null) return;

            try
            {
                SetState(MultiplayerConnectionState.StartingGame, "Relay sunucusu oluşturuluyor...");
                Allocation allocation = await RelayService.Instance.CreateAllocationAsync(MaxPlayers - 1);
                string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

                var relayServerData = new RelayServerData(allocation, "dtls");
                var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                transport.SetRelayServerData(relayServerData);

                CurrentLobby = await LobbyService.Instance.UpdateLobbyAsync(CurrentLobby.Id, new UpdateLobbyOptions
                {
                    Data = new Dictionary<string, DataObject>
                    {
                        { KeyRelayJoinCode, new DataObject(DataObject.VisibilityOptions.Member, joinCode) }
                    }
                });

                if (NetworkManager.Singleton.StartHost())
                {
                    SetState(MultiplayerConnectionState.InGame, "Oyun başlatılıyor...");
                    NetworkManager.Singleton.SceneManager.LoadScene(GameSceneName, LoadSceneMode.Single);
                }
                else
                {
                    ReportError("Host başlatılamadı.");
                }
            }
            catch (Exception ex)
            {
                ReportError($"Oyun başlatma hatası: {ex.Message}");
            }
        }

        private async Task JoinRelayAsClientAsync(string relayJoinCode)
        {
            if (_isConnectingToRelay) return;
            _isConnectingToRelay = true;

            try
            {
                SetState(MultiplayerConnectionState.StartingGame, "Oyuna bağlanılıyor...");
                JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(relayJoinCode);
                var relayServerData = new RelayServerData(joinAllocation, "dtls");
                var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                transport.SetRelayServerData(relayServerData);

                if (NetworkManager.Singleton.StartClient())
                {
                    SetState(MultiplayerConnectionState.InGame, "Sunucuya bağlandı.");
                }
                else
                {
                    ReportError("İstemci bağlantısı başlatılamadı.");
                }
            }
            catch (Exception ex)
            {
                ReportError($"Relay bağlantı hatası: {ex.Message}");
            }
            finally
            {
                _isConnectingToRelay = false;
            }
        }

        private async void HandleLobbyHeartbeat()
        {
            if (!IsLobbyHost || CurrentLobby == null) return;
            _heartbeatTimer -= Time.deltaTime;
            if (_heartbeatTimer <= 0f)
            {
                _heartbeatTimer = 15f;
                try
                {
                    await LobbyService.Instance.SendHeartbeatPingAsync(CurrentLobby.Id);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[MultiplayerManager] Heartbeat error: {ex.Message}");
                }
            }
        }

        private async void HandleLobbyPolling()
        {
            if (CurrentLobby == null || ConnectionState == MultiplayerConnectionState.InGame) return;
            _pollTimer -= Time.deltaTime;
            if (_pollTimer <= 0f)
            {
                _pollTimer = 1.5f;
                try
                {
                    Lobby updated = await LobbyService.Instance.GetLobbyAsync(CurrentLobby.Id);

                    // Check if local player was kicked
                    bool stillInLobby = updated.Players.Exists(p => p.Id == LocalPlayerId);
                    if (!stillInLobby)
                    {
                        CurrentLobby = null;
                        ReportError("Odadan çıkarıldınız.");
                        OnLobbyLeft?.Invoke();
                        return;
                    }

                    CurrentLobby = updated;
                    OnLobbyUpdated?.Invoke(CurrentLobby);

                    if (!IsLobbyHost && CurrentLobby.Data != null &&
                        CurrentLobby.Data.TryGetValue(KeyRelayJoinCode, out DataObject joinCodeObj) &&
                        !string.IsNullOrEmpty(joinCodeObj.Value))
                    {
                        await JoinRelayAsClientAsync(joinCodeObj.Value);
                    }
                }
                catch (LobbyServiceException ex) when (ex.Reason == LobbyExceptionReason.LobbyNotFound)
                {
                    CurrentLobby = null;
                    ReportError("Oda kapatıldı.");
                    OnLobbyLeft?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[MultiplayerManager] Poll error: {ex.Message}");
                }
            }
        }

        public List<LobbyPlayerInfo> GetLobbyPlayers()
        {
            var list = new List<LobbyPlayerInfo>();
            if (CurrentLobby == null) return list;

            foreach (var p in CurrentLobby.Players)
            {
                string name = p.Data != null && p.Data.TryGetValue(KeyPlayerName, out var nameObj)
                    ? nameObj.Value
                    : "Oyuncu";
                bool isReady = p.Data != null && p.Data.TryGetValue(KeyPlayerReady, out var readyObj) && readyObj.Value == "1";

                list.Add(new LobbyPlayerInfo
                {
                    PlayerId = p.Id,
                    DisplayName = name,
                    IsHost = p.Id == CurrentLobby.HostId,
                    IsReady = isReady
                });
            }
            return list;
        }

        private Player CreateLocalPlayerData(bool isReady)
        {
            return new Player
            {
                Data = new Dictionary<string, PlayerDataObject>
                {
                    { KeyPlayerName, new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, LocalPlayerName) },
                    { KeyPlayerReady, new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, isReady ? "1" : "0") }
                }
            };
        }
    }
}
