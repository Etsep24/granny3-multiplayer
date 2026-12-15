using System.Collections.Generic;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.UI;

namespace Granny3.Multiplayer.UI
{
    /// <summary>
    /// Full-featured 5-player Online Lobby UI: Create Room, Join by Code, Browse Open Rooms,
    /// Room Waiting Screen with 5 Player Cards, Host Badge, Ready/Not Ready, Kick, Start Game,
    /// Connection Status, and Error Notifications.
    /// </summary>
    public class LobbyUIController : MonoBehaviour
    {
        private MainMenuController _mainMenu;
        private Canvas _canvas;

        // Panels
        private GameObject _browserPanel;
        private GameObject _roomPanel;

        // Browser Controls
        private InputField _playerNameInput;
        private InputField _roomNameInput;
        private InputField _joinCodeInput;
        private Toggle _privateToggle;
        private Transform _lobbyListContainer;

        // Room Waiting Screen Controls
        private Text _roomTitleText;
        private Text _roomCodeText;
        private Text _playerCountText;
        private Transform _playerCardsContainer;
        private Button _readyButton;
        private Text _readyButtonText;
        private Button _startGameButton;

        // Status & Error
        private Text _statusBarText;
        private GameObject _errorBanner;
        private Text _errorBannerText;
        private float _errorTimer;

        private bool _localReady;

        private void Awake()
        {
            BuildUI();
        }

        private void OnEnable()
        {
            if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.OnConnectionStateChanged += HandleConnectionStateChanged;
                MultiplayerManager.Instance.OnLobbyUpdated += HandleLobbyUpdated;
                MultiplayerManager.Instance.OnLobbyLeft += HandleLobbyLeft;
                MultiplayerManager.Instance.OnErrorOccurred += HandleError;
            }
        }

        private void OnDisable()
        {
            if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.OnConnectionStateChanged -= HandleConnectionStateChanged;
                MultiplayerManager.Instance.OnLobbyUpdated -= HandleLobbyUpdated;
                MultiplayerManager.Instance.OnLobbyLeft -= HandleLobbyLeft;
                MultiplayerManager.Instance.OnErrorOccurred -= HandleError;
            }
        }

        private void Update()
        {
            if (_errorBanner != null && _errorBanner.activeSelf)
            {
                _errorTimer -= Time.unscaledDeltaTime;
                if (_errorTimer <= 0f)
                    _errorBanner.SetActive(false);
            }
        }

        public void SetMainMenu(MainMenuController mainMenu) => _mainMenu = mainMenu;

        public async void Show()
        {
            if (_canvas != null) _canvas.gameObject.SetActive(true);
            _browserPanel.SetActive(true);
            _roomPanel.SetActive(false);

            if (MultiplayerManager.Instance != null)
            {
                _playerNameInput.text = MultiplayerManager.Instance.LocalPlayerName;
                await MultiplayerManager.Instance.InitializeServicesAsync();
                RefreshLobbyList();
            }
        }

        public void Hide()
        {
            if (_canvas != null) _canvas.gameObject.SetActive(false);
        }

        private void BuildUI()
        {
            _canvas = UIThemeHelper.CreateResponsiveCanvas("LobbyCanvas");
            _canvas.sortingOrder = 55;

            GameObject bg = UIThemeHelper.CreatePanel(_canvas.transform, "LobbyBackground", UIThemeHelper.BgDark);

            // Top Status Bar
            GameObject statusBar = UIThemeHelper.CreatePanel(bg.transform, "StatusBar", UIThemeHelper.PanelBg);
            RectTransform sbrt = statusBar.GetComponent<RectTransform>();
            sbrt.anchorMin = new Vector2(0f, 0.92f);
            sbrt.anchorMax = new Vector2(1f, 1f);
            sbrt.offsetMin = Vector2.zero;
            sbrt.offsetMax = Vector2.zero;

            _statusBarText = UIThemeHelper.CreateText(statusBar.transform, "StatusText", "Bağlantı Durumu: Hazır", 24, UIThemeHelper.TextMuted, TextAnchor.MiddleLeft);
            RectTransform stRt = _statusBarText.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0.03f, 0f);
            stRt.anchorMax = new Vector2(0.75f, 1f);
            stRt.offsetMin = Vector2.zero;
            stRt.offsetMax = Vector2.zero;

            Button btnBackMenu = UIThemeHelper.CreateButton(statusBar.transform, "BtnBackMenu", "ANA MENÜ", UIThemeHelper.ButtonSecondary, 24);
            RectTransform bmRt = btnBackMenu.GetComponent<RectTransform>();
            bmRt.anchorMin = new Vector2(0.82f, 0.15f);
            bmRt.anchorMax = new Vector2(0.98f, 0.85f);
            bmRt.offsetMin = Vector2.zero;
            bmRt.offsetMax = Vector2.zero;
            btnBackMenu.onClick.AddListener(OnBackToMainMenu);

            BuildBrowserPanel(bg.transform);
            BuildRoomPanel(bg.transform);
            BuildErrorBanner(bg.transform);
        }

        private void BuildBrowserPanel(Transform parent)
        {
            _browserPanel = UIThemeHelper.CreatePanel(parent, "BrowserPanel", Color.clear);
            RectTransform brt = _browserPanel.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.03f, 0.04f);
            brt.anchorMax = new Vector2(0.97f, 0.90f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;

            // Left Column: Create & Join by Code
            GameObject leftCol = UIThemeHelper.CreatePanel(_browserPanel.transform, "LeftColumn", UIThemeHelper.PanelBg);
            RectTransform lrt = leftCol.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0f, 0f);
            lrt.anchorMax = new Vector2(0.42f, 1f);
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;

            VerticalLayoutGroup lvlg = leftCol.AddComponent<VerticalLayoutGroup>();
            lvlg.padding = new RectOffset(24, 24, 24, 24);
            lvlg.spacing = 16f;
            lvlg.childControlWidth = true;
            lvlg.childControlHeight = false;

            UIThemeHelper.CreateText(leftCol.transform, "LblName", "OYUNCU ADI", 22, UIThemeHelper.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 30;
            _playerNameInput = UIThemeHelper.CreateInputField(leftCol.transform, "PlayerNameInput", "Adınızı girin...");
            _playerNameInput.gameObject.AddComponent<LayoutElement>().preferredHeight = 56;
            _playerNameInput.onEndEdit.AddListener(val =>
            {
                if (MultiplayerManager.Instance != null && !string.IsNullOrWhiteSpace(val))
                {
                    MultiplayerManager.Instance.LocalPlayerName = val.Trim();
                    PlayerPrefs.SetString("MultiplayerPlayerName", val.Trim());
                }
            });

            UIThemeHelper.CreateText(leftCol.transform, "LblCreate", "ODA OLUŞTUR (MAKS. 5 OYUNCU)", 22, UIThemeHelper.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 30;
            _roomNameInput = UIThemeHelper.CreateInputField(leftCol.transform, "RoomNameInput", "Oda adı...");
            _roomNameInput.gameObject.AddComponent<LayoutElement>().preferredHeight = 56;

            GameObject privRow = new GameObject("PrivateRow");
            privRow.transform.SetParent(leftCol.transform, false);
            privRow.AddComponent<LayoutElement>().preferredHeight = 40;
            _privateToggle = privRow.AddComponent<Toggle>();
            Text privTxt = UIThemeHelper.CreateText(privRow.transform, "PrivLabel", "Gizli Oda (Sadece Kod ile)", 22, UIThemeHelper.TextPrimary, TextAnchor.MiddleLeft);
            RectTransform ptRt = privTxt.GetComponent<RectTransform>();
            ptRt.anchorMin = Vector2.zero;
            ptRt.anchorMax = Vector2.one;
            ptRt.offsetMin = new Vector2(10f, 0f);
            ptRt.offsetMax = Vector2.zero;
            _privateToggle.isOn = false;

            Button btnCreate = UIThemeHelper.CreateButton(leftCol.transform, "BtnCreateRoom", "ODA OLUŞTUR", UIThemeHelper.AccentCrimson, 28);
            btnCreate.gameObject.AddComponent<LayoutElement>().preferredHeight = 64;
            btnCreate.onClick.AddListener(OnCreateRoomClicked);

            UIThemeHelper.CreateText(leftCol.transform, "LblJoinCode", "ODA KODUYLA KATIL", 22, UIThemeHelper.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 30;
            _joinCodeInput = UIThemeHelper.CreateInputField(leftCol.transform, "JoinCodeInput", "Oda kodu (örn. ABC123)...");
            _joinCodeInput.gameObject.AddComponent<LayoutElement>().preferredHeight = 56;

            Button btnJoinCode = UIThemeHelper.CreateButton(leftCol.transform, "BtnJoinCode", "KODLA KATIL", UIThemeHelper.AccentBlue, 28);
            btnJoinCode.gameObject.AddComponent<LayoutElement>().preferredHeight = 64;
            btnJoinCode.onClick.AddListener(OnJoinByCodeClicked);

            // Right Column: Open Rooms List
            GameObject rightCol = UIThemeHelper.CreatePanel(_browserPanel.transform, "RightColumn", UIThemeHelper.PanelBg);
            RectTransform rrt = rightCol.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.45f, 0f);
            rrt.anchorMax = new Vector2(1f, 1f);
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;

            Text listHeader = UIThemeHelper.CreateText(rightCol.transform, "ListHeader", "AÇIK ODALAR", 28, UIThemeHelper.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            RectTransform lhRt = listHeader.GetComponent<RectTransform>();
            lhRt.anchorMin = new Vector2(0.04f, 0.88f);
            lhRt.anchorMax = new Vector2(0.65f, 0.98f);
            lhRt.offsetMin = Vector2.zero;
            lhRt.offsetMax = Vector2.zero;

            Button btnRefresh = UIThemeHelper.CreateButton(rightCol.transform, "BtnRefresh", "YENİLE", UIThemeHelper.ButtonSecondary, 24);
            RectTransform rfRt = btnRefresh.GetComponent<RectTransform>();
            rfRt.anchorMin = new Vector2(0.72f, 0.89f);
            rfRt.anchorMax = new Vector2(0.96f, 0.97f);
            rfRt.offsetMin = Vector2.zero;
            rfRt.offsetMax = Vector2.zero;
            btnRefresh.onClick.AddListener(RefreshLobbyList);

            GameObject listObj = new GameObject("LobbyListContainer");
            listObj.transform.SetParent(rightCol.transform, false);
            RectTransform lcRt = listObj.AddComponent<RectTransform>();
            lcRt.anchorMin = new Vector2(0.03f, 0.04f);
            lcRt.anchorMax = new Vector2(0.97f, 0.86f);
            lcRt.offsetMin = Vector2.zero;
            lcRt.offsetMax = Vector2.zero;
            VerticalLayoutGroup rvlg = listObj.AddComponent<VerticalLayoutGroup>();
            rvlg.spacing = 12f;
            rvlg.childControlWidth = true;
            rvlg.childControlHeight = false;
            _lobbyListContainer = listObj.transform;
        }

        private void BuildRoomPanel(Transform parent)
        {
            _roomPanel = UIThemeHelper.CreatePanel(parent, "RoomPanel", UIThemeHelper.PanelBg);
            RectTransform rrt = _roomPanel.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.05f, 0.04f);
            rrt.anchorMax = new Vector2(0.95f, 0.90f);
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;
            _roomPanel.SetActive(false);

            _roomTitleText = UIThemeHelper.CreateText(_roomPanel.transform, "RoomTitle", "ODA BEKLEME EKRANI", 34, UIThemeHelper.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            RectTransform rt1 = _roomTitleText.GetComponent<RectTransform>();
            rt1.anchorMin = new Vector2(0.04f, 0.86f);
            rt1.anchorMax = new Vector2(0.55f, 0.97f);
            rt1.offsetMin = Vector2.zero;
            rt1.offsetMax = Vector2.zero;

            _roomCodeText = UIThemeHelper.CreateText(_roomPanel.transform, "RoomCode", "KOD: ------", 28, UIThemeHelper.AccentCrimson, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform rt2 = _roomCodeText.GetComponent<RectTransform>();
            rt2.anchorMin = new Vector2(0.56f, 0.86f);
            rt2.anchorMax = new Vector2(0.78f, 0.97f);
            rt2.offsetMin = Vector2.zero;
            rt2.offsetMax = Vector2.zero;

            _playerCountText = UIThemeHelper.CreateText(_roomPanel.transform, "PlayerCount", "Oyuncular: 1 / 5", 28, UIThemeHelper.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            RectTransform rt3 = _playerCountText.GetComponent<RectTransform>();
            rt3.anchorMin = new Vector2(0.78f, 0.86f);
            rt3.anchorMax = new Vector2(0.96f, 0.97f);
            rt3.offsetMin = Vector2.zero;
            rt3.offsetMax = Vector2.zero;

            // Player Cards Container
            GameObject cardsObj = new GameObject("PlayerCards");
            cardsObj.transform.SetParent(_roomPanel.transform, false);
            RectTransform pcRt = cardsObj.AddComponent<RectTransform>();
            pcRt.anchorMin = new Vector2(0.04f, 0.18f);
            pcRt.anchorMax = new Vector2(0.96f, 0.83f);
            pcRt.offsetMin = Vector2.zero;
            pcRt.offsetMax = Vector2.zero;
            VerticalLayoutGroup pvlg = cardsObj.AddComponent<VerticalLayoutGroup>();
            pvlg.spacing = 12f;
            pvlg.childControlWidth = true;
            pvlg.childControlHeight = false;
            _playerCardsContainer = cardsObj.transform;

            // Bottom Action Bar
            Button btnLeave = UIThemeHelper.CreateButton(_roomPanel.transform, "BtnLeave", "ODADAN AYRIL", UIThemeHelper.ButtonSecondary, 26);
            RectTransform blRt = btnLeave.GetComponent<RectTransform>();
            blRt.anchorMin = new Vector2(0.04f, 0.04f);
            blRt.anchorMax = new Vector2(0.28f, 0.14f);
            blRt.offsetMin = Vector2.zero;
            blRt.offsetMax = Vector2.zero;
            btnLeave.onClick.AddListener(OnLeaveRoomClicked);

            _readyButton = UIThemeHelper.CreateButton(_roomPanel.transform, "BtnReady", "HAZIR DEĞİL", UIThemeHelper.AccentBlue, 26);
            RectTransform brdRt = _readyButton.GetComponent<RectTransform>();
            brdRt.anchorMin = new Vector2(0.36f, 0.04f);
            brdRt.anchorMax = new Vector2(0.64f, 0.14f);
            brdRt.offsetMin = Vector2.zero;
            brdRt.offsetMax = Vector2.zero;
            _readyButtonText = _readyButton.GetComponentInChildren<Text>();
            _readyButton.onClick.AddListener(OnToggleReadyClicked);

            _startGameButton = UIThemeHelper.CreateButton(_roomPanel.transform, "BtnStartGame", "OYUNU BAŞLAT", UIThemeHelper.AccentGreen, 26);
            RectTransform bsRt = _startGameButton.GetComponent<RectTransform>();
            bsRt.anchorMin = new Vector2(0.70f, 0.04f);
            bsRt.anchorMax = new Vector2(0.96f, 0.14f);
            bsRt.offsetMin = Vector2.zero;
            bsRt.offsetMax = Vector2.zero;
            _startGameButton.onClick.AddListener(OnStartGameClicked);
        }

        private void BuildErrorBanner(Transform parent)
        {
            _errorBanner = UIThemeHelper.CreatePanel(parent, "ErrorBanner", new Color(0.75f, 0.12f, 0.12f, 0.95f));
            RectTransform ert = _errorBanner.GetComponent<RectTransform>();
            ert.anchorMin = new Vector2(0.2f, 0.02f);
            ert.anchorMax = new Vector2(0.8f, 0.09f);
            ert.offsetMin = Vector2.zero;
            ert.offsetMax = Vector2.zero;

            _errorBannerText = UIThemeHelper.CreateText(_errorBanner.transform, "ErrorText", "", 24, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform etRt = _errorBannerText.GetComponent<RectTransform>();
            etRt.anchorMin = Vector2.zero;
            etRt.anchorMax = Vector2.one;
            etRt.offsetMin = new Vector2(12f, 4f);
            etRt.offsetMax = new Vector2(-12f, -4f);
            _errorBanner.SetActive(false);
        }

        private async void OnCreateRoomClicked()
        {
            if (MultiplayerManager.Instance == null) return;
            bool ok = await MultiplayerManager.Instance.CreateLobbyAsync(_roomNameInput.text, _privateToggle.isOn);
            if (ok) ShowRoomScreen();
        }

        private async void OnJoinByCodeClicked()
        {
            if (MultiplayerManager.Instance == null) return;
            bool ok = await MultiplayerManager.Instance.JoinLobbyByCodeAsync(_joinCodeInput.text);
            if (ok) ShowRoomScreen();
        }

        private async void RefreshLobbyList()
        {
            if (MultiplayerManager.Instance == null) return;
            foreach (Transform child in _lobbyListContainer) Destroy(child.gameObject);

            List<LobbySummaryInfo> lobbies = await MultiplayerManager.Instance.QueryPublicLobbiesAsync();
            if (lobbies.Count == 0)
            {
                UIThemeHelper.CreateText(_lobbyListContainer, "EmptyText", "Şu anda açık oda bulunamadı.", 24, UIThemeHelper.TextMuted)
                    .gameObject.AddComponent<LayoutElement>().preferredHeight = 60;
                return;
            }

            foreach (var lobby in lobbies)
            {
                GameObject row = UIThemeHelper.CreatePanel(_lobbyListContainer, "LobbyRow_" + lobby.LobbyId, UIThemeHelper.CardBg);
                row.AddComponent<LayoutElement>().preferredHeight = 68;

                Text info = UIThemeHelper.CreateText(row.transform, "Info", $"{lobby.LobbyName}   [{lobby.CurrentPlayers}/{lobby.MaxPlayers}]", 24, UIThemeHelper.TextPrimary, TextAnchor.MiddleLeft);
                RectTransform irt = info.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.03f, 0f);
                irt.anchorMax = new Vector2(0.72f, 1f);
                irt.offsetMin = Vector2.zero;
                irt.offsetMax = Vector2.zero;

                Button joinBtn = UIThemeHelper.CreateButton(row.transform, "JoinBtn", "KATIL", UIThemeHelper.AccentGreen, 22);
                RectTransform jrt = joinBtn.GetComponent<RectTransform>();
                jrt.anchorMin = new Vector2(0.75f, 0.12f);
                jrt.anchorMax = new Vector2(0.97f, 0.88f);
                jrt.offsetMin = Vector2.zero;
                jrt.offsetMax = Vector2.zero;

                string id = lobby.LobbyId;
                joinBtn.onClick.AddListener(async () =>
                {
                    if (await MultiplayerManager.Instance.JoinLobbyByIdAsync(id))
                        ShowRoomScreen();
                });
            }
        }

        private void ShowRoomScreen()
        {
            _browserPanel.SetActive(false);
            _roomPanel.SetActive(true);
            _localReady = false;
            HandleLobbyUpdated(MultiplayerManager.Instance.CurrentLobby);
        }

        private void HandleLobbyUpdated(Lobby lobby)
        {
            if (lobby == null) return;

            _roomTitleText.text = lobby.Name;
            _roomCodeText.text = $"KOD: {lobby.LobbyCode}";
            _playerCountText.text = $"Oyuncular: {lobby.Players.Count} / {lobby.MaxPlayers}";

            bool isHost = MultiplayerManager.Instance.IsLobbyHost;
            _startGameButton.gameObject.SetActive(isHost);

            foreach (Transform child in _playerCardsContainer) Destroy(child.gameObject);

            List<LobbyPlayerInfo> players = MultiplayerManager.Instance.GetLobbyPlayers();
            foreach (var p in players)
            {
                GameObject card = UIThemeHelper.CreatePanel(_playerCardsContainer, "PlayerCard_" + p.PlayerId, UIThemeHelper.CardBg);
                card.AddComponent<LayoutElement>().preferredHeight = 68;

                string hostTag = p.IsHost ? " [HOST]" : "";
                Text nameTxt = UIThemeHelper.CreateText(card.transform, "Name", p.DisplayName + hostTag, 26, UIThemeHelper.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                RectTransform nrt = nameTxt.GetComponent<RectTransform>();
                nrt.anchorMin = new Vector2(0.03f, 0f);
                nrt.anchorMax = new Vector2(0.55f, 1f);
                nrt.offsetMin = Vector2.zero;
                nrt.offsetMax = Vector2.zero;

                string readyStr = p.IsReady ? "HAZIR" : "BEKLİYOR";
                Color readyCol = p.IsReady ? UIThemeHelper.AccentGreen : UIThemeHelper.TextMuted;
                Text readyTxt = UIThemeHelper.CreateText(card.transform, "Ready", readyStr, 24, readyCol, TextAnchor.MiddleCenter, FontStyle.Bold);
                RectTransform rrt = readyTxt.GetComponent<RectTransform>();
                rrt.anchorMin = new Vector2(0.56f, 0f);
                rrt.anchorMax = new Vector2(0.76f, 1f);
                rrt.offsetMin = Vector2.zero;
                rrt.offsetMax = Vector2.zero;

                if (isHost && !p.IsHost)
                {
                    Button kickBtn = UIThemeHelper.CreateButton(card.transform, "KickBtn", "ÇIKAR", UIThemeHelper.AccentCrimson, 20);
                    RectTransform krt = kickBtn.GetComponent<RectTransform>();
                    krt.anchorMin = new Vector2(0.80f, 0.15f);
                    krt.anchorMax = new Vector2(0.97f, 0.85f);
                    krt.offsetMin = Vector2.zero;
                    krt.offsetMax = Vector2.zero;
                    string pid = p.PlayerId;
                    kickBtn.onClick.AddListener(async () => await MultiplayerManager.Instance.KickPlayerAsync(pid));
                }
            }
        }

        private async void OnToggleReadyClicked()
        {
            _localReady = !_localReady;
            if (_readyButtonText != null)
                _readyButtonText.text = _localReady ? "HAZIR" : "HAZIR DEĞİL";
            await MultiplayerManager.Instance.ToggleReadyAsync(_localReady);
        }

        private async void OnStartGameClicked()
        {
            await MultiplayerManager.Instance.StartGameAsHostAsync();
        }

        private async void OnLeaveRoomClicked()
        {
            await MultiplayerManager.Instance.LeaveLobbyAsync();
        }

        private void HandleLobbyLeft()
        {
            _roomPanel.SetActive(false);
            _browserPanel.SetActive(true);
            RefreshLobbyList();
        }

        private void HandleConnectionStateChanged(MultiplayerConnectionState state, string message)
        {
            if (_statusBarText != null)
                _statusBarText.text = $"Bağlantı Durumu: {message}";
        }

        private void HandleError(string message)
        {
            if (_errorBanner != null && _errorBannerText != null)
            {
                _errorBannerText.text = message;
                _errorBanner.SetActive(true);
                _errorTimer = 4f;
            }
        }

        private async void OnBackToMainMenu()
        {
            if (MultiplayerManager.Instance != null && MultiplayerManager.Instance.CurrentLobby != null)
            {
                await MultiplayerManager.Instance.LeaveLobbyAsync();
            }
            Hide();
            if (_mainMenu != null) _mainMenu.ShowMainMenu();
        }
    }
}
