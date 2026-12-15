using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Granny3.Multiplayer.UI
{
    /// <summary>
    /// Professional, responsive mobile main menu for Granny 3 Evolved.
    /// Provides Singleplayer (OYNA), Online Multiplayer, Settings (AYARLAR), Credits (KREDİLER), and Quit (ÇIKIŞ).
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private LobbyUIController lobbyUI;

        private Canvas _canvas;
        private GameObject _mainPanel;
        private GameObject _settingsPanel;
        private GameObject _creditsPanel;
        private CanvasGroup _mainGroup;

        private void Awake()
        {
            EnsureEventSystem();
            BuildUI();
            if (lobbyUI == null)
                lobbyUI = FindFirstObjectByType<LobbyUIController>();
            if (lobbyUI == null)
            {
                GameObject lobbyObj = new GameObject("LobbyUIController");
                lobbyUI = lobbyObj.AddComponent<LobbyUIController>();
            }
            lobbyUI.SetMainMenu(this);
            lobbyUI.Hide();
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<EventSystem>();
                esObj.AddComponent<StandaloneInputModule>();
            }
        }

        private void Start()
        {
            ShowMainMenu();
        }

        private void BuildUI()
        {
            _canvas = UIThemeHelper.CreateResponsiveCanvas("MainMenuCanvas");
            _canvas.sortingOrder = 40;

            GameObject bg = UIThemeHelper.CreatePanel(_canvas.transform, "Background", UIThemeHelper.BgDark);

            // Main Menu Panel
            _mainPanel = UIThemeHelper.CreatePanel(bg.transform, "MainMenuPanel", Color.clear);
            _mainGroup = _mainPanel.AddComponent<CanvasGroup>();

            // Title
            Text title = UIThemeHelper.CreateText(_mainPanel.transform, "Title", "GRANNY 3 EVOLVED", 72, UIThemeHelper.TextPrimary, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform titleRt = title.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.1f, 0.74f);
            titleRt.anchorMax = new Vector2(0.9f, 0.90f);
            titleRt.offsetMin = Vector2.zero;
            titleRt.offsetMax = Vector2.zero;

            Text subtitle = UIThemeHelper.CreateText(_mainPanel.transform, "Subtitle", "5 KİŞİLİK ONLINE MULTIPLAYER SÜRÜMÜ", 28, UIThemeHelper.AccentCrimson, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform subRt = subtitle.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0.1f, 0.68f);
            subRt.anchorMax = new Vector2(0.9f, 0.74f);
            subRt.offsetMin = Vector2.zero;
            subRt.offsetMax = Vector2.zero;

            // Button Stack
            GameObject stack = new GameObject("ButtonStack");
            stack.transform.SetParent(_mainPanel.transform, false);
            RectTransform stackRt = stack.AddComponent<RectTransform>();
            stackRt.anchorMin = new Vector2(0.30f, 0.14f);
            stackRt.anchorMax = new Vector2(0.70f, 0.64f);
            stackRt.offsetMin = Vector2.zero;
            stackRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = stack.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = true;

            Button btnPlay = UIThemeHelper.CreateButton(stack.transform, "BtnPlay", "OYNA", UIThemeHelper.ButtonSecondary, 34);
            btnPlay.onClick.AddListener(OnPlaySingleplayer);

            Button btnOnline = UIThemeHelper.CreateButton(stack.transform, "BtnOnline", "ONLINE MULTIPLAYER", UIThemeHelper.AccentCrimson, 34);
            btnOnline.onClick.AddListener(OnOpenOnlineMultiplayer);

            Button btnSettings = UIThemeHelper.CreateButton(stack.transform, "BtnSettings", "AYARLAR", UIThemeHelper.ButtonSecondary, 32);
            btnSettings.onClick.AddListener(() => SwitchPanel(_settingsPanel));

            Button btnCredits = UIThemeHelper.CreateButton(stack.transform, "BtnCredits", "KREDİLER", UIThemeHelper.ButtonSecondary, 32);
            btnCredits.onClick.AddListener(() => SwitchPanel(_creditsPanel));

            Button btnQuit = UIThemeHelper.CreateButton(stack.transform, "BtnQuit", "ÇIKIŞ", new Color(0.15f, 0.16f, 0.20f, 1f), 30);
            btnQuit.onClick.AddListener(OnQuit);

            BuildSettingsPanel(bg.transform);
            BuildCreditsPanel(bg.transform);
        }

        private void BuildSettingsPanel(Transform parent)
        {
            _settingsPanel = UIThemeHelper.CreatePanel(parent, "SettingsPanel", UIThemeHelper.PanelBg);
            _settingsPanel.SetActive(false);

            Text header = UIThemeHelper.CreateText(_settingsPanel.transform, "Header", "AYARLAR", 48, UIThemeHelper.TextPrimary, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.2f, 0.80f);
            hrt.anchorMax = new Vector2(0.8f, 0.92f);
            hrt.offsetMin = Vector2.zero;
            hrt.offsetMax = Vector2.zero;

            // Sensitivity
            CreateSliderRow(_settingsPanel.transform, "Hassasiyet", 0.62f, 0.72f, 0.5f, 6f,
                PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2f),
                val => PlayerPrefs.SetFloat(GameSettingsKeys.Sensitivity, val));

            // Audio Volume
            CreateSliderRow(_settingsPanel.transform, "Ses Seviyesi", 0.48f, 0.58f, 0f, 1f,
                AudioListener.volume,
                val => { AudioListener.volume = val; PlayerPrefs.SetFloat("MasterVolume", val); });

            Button btnBack = UIThemeHelper.CreateButton(_settingsPanel.transform, "BtnBack", "GERİ DÖN", UIThemeHelper.AccentCrimson, 32);
            RectTransform brt = btnBack.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.35f, 0.14f);
            brt.anchorMax = new Vector2(0.65f, 0.24f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            btnBack.onClick.AddListener(ShowMainMenu);
        }

        private void CreateSliderRow(Transform parent, string labelText, float minY, float maxY, float minVal, float maxVal, float currentVal, UnityEngine.Events.UnityAction<float> onChanged)
        {
            GameObject row = new GameObject(labelText + "Row");
            row.transform.SetParent(parent, false);
            RectTransform rt = row.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.25f, minY);
            rt.anchorMax = new Vector2(0.75f, maxY);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Text lbl = UIThemeHelper.CreateText(row.transform, "Label", labelText, 30, UIThemeHelper.TextPrimary, TextAnchor.MiddleLeft);
            RectTransform lrt = lbl.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0f, 0f);
            lrt.anchorMax = new Vector2(0.4f, 1f);
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;

            GameObject sliderObj = new GameObject("Slider");
            sliderObj.transform.SetParent(row.transform, false);
            RectTransform srt = sliderObj.AddComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.45f, 0.25f);
            srt.anchorMax = new Vector2(1f, 0.75f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;

            Image bg = sliderObj.AddComponent<Image>();
            bg.color = UIThemeHelper.CardBg;

            Slider slider = sliderObj.AddComponent<Slider>();
            slider.minValue = minVal;
            slider.maxValue = maxVal;
            slider.value = currentVal;
            slider.onValueChanged.AddListener(onChanged);
        }

        private void BuildCreditsPanel(Transform parent)
        {
            _creditsPanel = UIThemeHelper.CreatePanel(parent, "CreditsPanel", UIThemeHelper.PanelBg);
            _creditsPanel.SetActive(false);

            Text header = UIThemeHelper.CreateText(_creditsPanel.transform, "Header", "KREDİLER", 48, UIThemeHelper.TextPrimary, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.2f, 0.80f);
            hrt.anchorMax = new Vector2(0.8f, 0.92f);
            hrt.offsetMin = Vector2.zero;
            hrt.offsetMax = Vector2.zero;

            Text body = UIThemeHelper.CreateText(_creditsPanel.transform, "Body",
                "Granny 3 Evolved - Online Multiplayer Edition\n\n" +
                "• 5 Oyunculu Online Co-op / Hayatta Kalma (Unity Netcode + Relay + Lobby)\n" +
                "• Mobil Dokunmatik Kontroller & Çapraz İnternet Bağlantısı\n" +
                "• Tüm hakları geliştiricilere aittir.",
                28, UIThemeHelper.TextMuted, TextAnchor.MiddleCenter);
            RectTransform brt = body.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.15f, 0.32f);
            brt.anchorMax = new Vector2(0.85f, 0.75f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;

            Button btnBack = UIThemeHelper.CreateButton(_creditsPanel.transform, "BtnBack", "GERİ DÖN", UIThemeHelper.AccentCrimson, 32);
            RectTransform backRt = btnBack.GetComponent<RectTransform>();
            backRt.anchorMin = new Vector2(0.35f, 0.14f);
            backRt.anchorMax = new Vector2(0.65f, 0.24f);
            backRt.offsetMin = Vector2.zero;
            backRt.offsetMax = Vector2.zero;
            btnBack.onClick.AddListener(ShowMainMenu);
        }

        public void ShowMainMenu()
        {
            _mainPanel.SetActive(true);
            _settingsPanel.SetActive(false);
            _creditsPanel.SetActive(false);
            StartCoroutine(FadeInGroup(_mainGroup));
        }

        private void SwitchPanel(GameObject target)
        {
            _mainPanel.SetActive(false);
            _settingsPanel.SetActive(target == _settingsPanel);
            _creditsPanel.SetActive(target == _creditsPanel);
        }

        private IEnumerator FadeInGroup(CanvasGroup group)
        {
            if (group == null) yield break;
            group.alpha = 0f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime * 4f;
                group.alpha = Mathf.Clamp01(t);
                yield return null;
            }
            group.alpha = 1f;
        }

        private void OnPlaySingleplayer()
        {
            SceneManager.LoadScene(MultiplayerManager.GameSceneName);
        }

        private void OnOpenOnlineMultiplayer()
        {
            _mainPanel.SetActive(false);
            if (lobbyUI != null) lobbyUI.Show();
        }

        private void OnQuit()
        {
            Application.Quit();
        }
    }
}
