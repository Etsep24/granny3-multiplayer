using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Granny3OSP.UI
{
    /// <summary>
    /// UI Toolkit controller for all in-game HUD, blood/black overlays, day banners,
    /// pause menu, keybind rebinding, and confirmation modals in Scene.unity.
    /// </summary>
    public class GameHUDController : MonoBehaviour
    {
        public static GameHUDController Instance { get; private set; }

        [Header("UI Toolkit Document")]
        public UIDocument uiDocument;

        [Header("Dynamic Sprites")]
        public Sprite[] daySprites; // 0..4 => Day1..Day5
        public Sprite bedHideSprite;
        public Sprite sofaHideSprite;
        public Sprite normalLockpickSprite;
        public Sprite nightmareLockpickSprite;
        public Sprite normalPaperSprite;
        public Sprite nightmarePaperSprite;
        public Sprite normalTicketSprite;
        public Sprite nightmareTicketSprite;
        public Sprite stoneNormalSprite;
        public Sprite stoneLavaSprite;
        public Sprite stoneIceSprite;
        public Sprite stonePowerSprite;

        private VisualElement _root;
        private VisualElement _mainUI;
        private VisualElement _bloodScreen, _bloodScreenSlendrina, _tvScreenSlender, _bloodScreenBiten, _bloodScreenDay4, _bloodScreenPlayerHit, _bloodScreenEnd;
        private VisualElement _blackStart, _blackEnd, _gameOverText, _theEndText;
        private VisualElement _dayBanner;

        private Label _timerLabel, _dropHint, _grannyGoneText, _grandpaGoneText, _itemHighlightText, _needHintText;
        private VisualElement _crosshair, _doorHighlight, _othersHighlight, _climbHighlight;
        private VisualElement _lockPickPresence, _holdEPickLockHint, _lockPickRelated, _lockpickMeterFill;
        private VisualElement _removeBearTrap, _bearTrapFill;
        private VisualElement _ammoUI, _ammo1, _ammo2;
        private VisualElement _stone1, _stone2, _stone3;
        private VisualElement _paperPanel, _ticketNormal, _ticketIntense;
        private Label _paperText, _shootGun, _shootSling, _batonUse, _throwDynamite, _blastBook;
        private Button _bedActionBtn;

        // Pause & Keybind & Modals
        private VisualElement _pauseMenu, _gameInfoOverlay, _keybindMenu, _areYouSureQuit, _areYouSureRestart;
        private Toggle _pauseMusicToggle;
        private Slider _pauseSensSlider, _pauseVolSlider;
        private Label _statDiff, _statGranny, _statGrandpa, _statSlendrina, _statPreset, _statExtras;
        private Label _vStatDiff, _vStatGranny, _vStatGrandpa, _vStatSlendrina, _vStatPreset, _vStatExtras;
        private Label _kbActionTitle, _kbSaveEnterText;
        private Button _kbRebindBtn;
        private bool _standaloneInfoVisible;

        private bool _bound;

        public Paused PausedRef { get; set; }
        public KeyBindManage KeyBindRef { get; set; }
        public Action ActiveBedExitCallback { get; set; }

        private void Awake()
        {
            Instance = this;
            EnsureDocument();
        }

        private void OnEnable()
        {
            EnsureDocument();
            BindUI();
        }

        private void EnsureDocument()
        {
            if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null) uiDocument = gameObject.AddComponent<UIDocument>();
            if (uiDocument.panelSettings == null)
            {
                var ps = Resources.Load<PanelSettings>("UI/OSPPanelSettings");
                if (ps != null) uiDocument.panelSettings = ps;
            }
            if (uiDocument.visualTreeAsset == null)
            {
                var vta = Resources.Load<VisualTreeAsset>("UI/Layouts/GameHUD");
                if (vta != null) uiDocument.visualTreeAsset = vta;
            }
        }

        public void BindUI()
        {
            if (uiDocument == null) return;
            _root = uiDocument.rootVisualElement;
            if (_root == null || _bound) return;
            _bound = true;

            _mainUI = _root.Q<VisualElement>("MainUIElements");
            _bloodScreen = _root.Q<VisualElement>("BloodScreen");
            _bloodScreenSlendrina = _root.Q<VisualElement>("BloodScreenSlendrina");
            _tvScreenSlender = _root.Q<VisualElement>("TVScreenSlender");
            _bloodScreenBiten = _root.Q<VisualElement>("BloodScreenBiten");
            _bloodScreenDay4 = _root.Q<VisualElement>("BloodScreenDay4");
            _bloodScreenPlayerHit = _root.Q<VisualElement>("BloodScreenPlayerHit");
            _bloodScreenEnd = _root.Q<VisualElement>("BloodScreenEnd");

            _blackStart = _root.Q<VisualElement>("BlackScreenStart");
            _blackEnd = _root.Q<VisualElement>("BlackScreenEnd");
            _gameOverText = _root.Q<VisualElement>("GameOverText");
            _theEndText = _root.Q<VisualElement>("TheEndText");
            _dayBanner = _root.Q<VisualElement>("DayBanner");

            _timerLabel = _root.Q<Label>("TimerGame");
            _dropHint = _root.Q<Label>("DropObjectAction");
            _grannyGoneText = _root.Q<Label>("GrannyGoneManage");
            _grandpaGoneText = _root.Q<Label>("GrandpaGoneManage");
            _itemHighlightText = _root.Q<Label>("TextItemHighlight");
            _needHintText = _root.Q<Label>("TextNeedToDoWhatever");

            _crosshair = _root.Q<VisualElement>("Crosshair");
            _doorHighlight = _root.Q<VisualElement>("DoorHighlight");
            _othersHighlight = _root.Q<VisualElement>("OthersHighlight");
            _climbHighlight = _root.Q<VisualElement>("ClimbHighlight");

            _lockPickPresence = _root.Q<VisualElement>("LockPickPresenceUI");
            _holdEPickLockHint = _root.Q<VisualElement>("HoldEPickLockPickHint");
            _lockPickRelated = _root.Q<VisualElement>("LockPickRelated");
            _lockpickMeterFill = _root.Q<VisualElement>("LockpickMeterFill");

            _removeBearTrap = _root.Q<VisualElement>("RemoveBeartrapAction");
            _bearTrapFill = _root.Q<VisualElement>("BearTrapHealthFill");

            _ammoUI = _root.Q<VisualElement>("AmmoUI");
            _ammo1 = _root.Q<VisualElement>("Ammo1");
            _ammo2 = _root.Q<VisualElement>("Ammo2");
            _stone1 = _root.Q<VisualElement>("Stone1");
            _stone2 = _root.Q<VisualElement>("Stone2");
            _stone3 = _root.Q<VisualElement>("Stone3");

            _paperPanel = _root.Q<VisualElement>("PaperNumberRegister");
            _paperText = _root.Q<Label>("PaperNumberText");
            _ticketNormal = _root.Q<VisualElement>("TicketUI");
            _ticketIntense = _root.Q<VisualElement>("TicketUIIntense");

            _shootGun = _root.Q<Label>("ShootGun");
            _shootSling = _root.Q<Label>("ShootSlingshot");
            _batonUse = _root.Q<Label>("BatonUse");
            _throwDynamite = _root.Q<Label>("ThrowDynamite");
            _blastBook = _root.Q<Label>("BlastBook");

            _bedActionBtn = _root.Q<Button>("BedActionButton");
            if (_bedActionBtn != null)
                _bedActionBtn.clicked += () => ActiveBedExitCallback?.Invoke();

            // Pause menu & modals
            _pauseMenu = _root.Q<VisualElement>("SettingsOpened");
            _gameInfoOverlay = _root.Q<VisualElement>("GameInfoOverlay");
            _keybindMenu = _root.Q<VisualElement>("KeyBindManagement");
            _areYouSureQuit = _root.Q<VisualElement>("AreYouSureUI");
            _areYouSureRestart = _root.Q<VisualElement>("AreYouSureUIRES");

            _pauseMusicToggle = _root.Q<Toggle>("PauseMusicT");
            _pauseSensSlider = _root.Q<Slider>("PauseSensitivity");
            _pauseVolSlider = _root.Q<Slider>("PauseVolume");

            _statDiff = _root.Q<Label>("Difficulty_Status");
            _statGranny = _root.Q<Label>("Status_Granny");
            _statGrandpa = _root.Q<Label>("Status_Grandpa");
            _statSlendrina = _root.Q<Label>("Status_Slendrina");
            _statPreset = _root.Q<Label>("Status_SeedSystem");
            _statExtras = _root.Q<Label>("Status_Extras");

            _vStatDiff = _root.Q<Label>("V_Difficulty_Status");
            _vStatGranny = _root.Q<Label>("V_Status_Granny");
            _vStatGrandpa = _root.Q<Label>("V_Status_Grandpa");
            _vStatSlendrina = _root.Q<Label>("V_Status_Slendrina");
            _vStatPreset = _root.Q<Label>("V_Status_SeedSystem");
            _vStatExtras = _root.Q<Label>("V_Status_Extras");

            _kbActionTitle = _root.Q<Label>("KBActionTitle");
            _kbSaveEnterText = _root.Q<Label>("KBSaveEnterText");
            _kbRebindBtn = _root.Q<Button>("KBRebindButton");

            if (_pauseMusicToggle != null)
            {
                _pauseMusicToggle.SetValueWithoutNotify(GameSettingsKeys.GetBool(GameSettingsKeys.MusicEnabled, true));
                _pauseMusicToggle.RegisterValueChangedCallback(evt =>
                {
                    GameSettingsKeys.SetBool(GameSettingsKeys.MusicEnabled, evt.newValue);
                    PausedRef?.ClickSound?.Play();
                });
            }
            if (_pauseSensSlider != null)
            {
                _pauseSensSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2f));
                _pauseSensSlider.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat(GameSettingsKeys.Sensitivity, evt.newValue);
                    PausedRef?.SensitivitySlider();
                });
            }
            if (_pauseVolSlider != null)
            {
                _pauseVolSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(GameSettingsKeys.Volume, 0.8f));
                _pauseVolSlider.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat(GameSettingsKeys.Volume, evt.newValue);
                    AudioListener.volume = evt.newValue;
                });
            }

            BindBtn("PauseRebindB", () =>
            {
                PausedRef?.ClickSound?.Play();
                SetVisible(_pauseMenu, false);
                SetVisible(_keybindMenu, true);
                KeyBindRef?.RefreshUI();
            });
            BindBtn("PauseResumeB", () => { PausedRef?.ClickSound?.Play(); PausedRef?.ResumeGame(); });
            BindBtn("PauseRestartB", () => { PausedRef?.ClickSound?.Play(); SetVisible(_pauseMenu, false); SetVisible(_areYouSureRestart, true); });
            BindBtn("PauseQuitB", () => { PausedRef?.ClickSound?.Play(); SetVisible(_pauseMenu, false); SetVisible(_areYouSureQuit, true); });

            BindBtn("QuitYesB", () => { PausedRef?.ClickSound?.Play(); PausedRef?.GoToMainMenu(); });
            BindBtn("QuitNoB", () => { PausedRef?.ClickSound?.Play(); SetVisible(_areYouSureQuit, false); SetVisible(_pauseMenu, true); });
            BindBtn("RestartYesB", () => { PausedRef?.ClickSound?.Play(); PausedRef?.RestartP(); });
            BindBtn("RestartNoB", () => { PausedRef?.ClickSound?.Play(); SetVisible(_areYouSureRestart, false); SetVisible(_pauseMenu, true); });

            BindBtn("KBArrowBack", () => { PausedRef?.ClickSound?.Play(); KeyBindRef?.BackOrNextTab(-1); });
            BindBtn("KBArrowNext", () => { PausedRef?.ClickSound?.Play(); KeyBindRef?.BackOrNextTab(1); });
            BindBtn("KBRebindButton", () => { PausedRef?.ClickSound?.Play(); KeyBindRef?.StartCurrentTabRebind(); });
            BindBtn("KBBackB", () =>
            {
                PausedRef?.ClickSound?.Play();
                if (KeyBindRef != null) KeyBindRef.WaitingForKey = false;
                SetVisible(_keybindMenu, false);
                SetVisible(_pauseMenu, true);
            });

            ApplyNightmareHUDTheme(GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false));
            RefreshGameInfoStats();
        }

        private void BindBtn(string name, Action cb)
        {
            var b = _root.Q<Button>(name);
            if (b != null) b.clicked += cb;
        }

        public void SetMainHudVisible(bool visible) => SetVisible(_mainUI, visible);
        public void SetBlackStartAlpha(float a)
        {
            if (_blackStart == null) return;
            _blackStart.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, Mathf.Clamp01(a)));
            _blackStart.style.display = a <= 0.005f ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void SetBlackEndVisible(bool visible, float alpha = 1f)
        {
            if (_blackEnd == null) return;
            float a = Mathf.Clamp01(alpha);
            _blackEnd.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, a));
            SetVisible(_blackEnd, visible && a > 0.005f);
        }

        public void ShowGameOverBanner(bool visible) => SetVisible(_gameOverText, visible);
        public void ShowTheEndBanner(bool visible) => SetVisible(_theEndText, visible);

        public void ShowDayBanner(int dayIndex, float alpha)
        {
            if (_dayBanner == null) return;
            if (alpha <= 0.005f || dayIndex < 1 || dayIndex > 5)
            {
                _dayBanner.AddToClassList("hidden");
                return;
            }
            _dayBanner.RemoveFromClassList("hidden");
            if (daySprites != null && dayIndex - 1 < daySprites.Length && daySprites[dayIndex - 1] != null)
                _dayBanner.style.backgroundImage = new StyleBackground(daySprites[dayIndex - 1]);
            _dayBanner.style.unityBackgroundImageTintColor = new StyleColor(new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
        }

        public void SetBloodScreenAlpha(float alpha)
        {
            if (_bloodScreen != null)
                _bloodScreen.style.unityBackgroundImageTintColor = new StyleColor(new Color(1f, 0f, 0f, Mathf.Clamp01(alpha)));
        }

        public void SetSlendrinaBloodAlpha(float alpha)
        {
            if (_bloodScreenSlendrina != null)
                _bloodScreenSlendrina.style.unityBackgroundImageTintColor = new StyleColor(new Color(1f, 0f, 0f, Mathf.Clamp01(alpha)));
        }

        public void SetTVGrainVisible(bool visible) => SetVisible(_tvScreenSlender, visible);
        public void SetBitenVisible(bool visible) => SetVisible(_bloodScreenBiten, visible);
        public void SetDay4BloodVisible(bool visible) => SetVisible(_bloodScreenDay4, visible);
        public void SetPlayerHitVisible(bool visible) => SetVisible(_bloodScreenPlayerHit, visible);
        public void SetEndBloodVisible(bool visible) => SetVisible(_bloodScreenEnd, visible);

        public void SetTimerVisible(bool visible) => SetVisible(_timerLabel, visible);
        public void SetTimerText(string text) { if (_timerLabel != null) _timerLabel.text = text; }

        public void SetReticleState(bool doorRing, bool otherRing, bool climbRing)
        {
            SetVisible(_doorHighlight, doorRing);
            SetVisible(_othersHighlight, otherRing);
            SetVisible(_climbHighlight, climbRing);
        }

        public void SetDropPrompt(bool visible, string keyLabel = "Space")
        {
            SetVisible(_dropHint, visible);
            if (_dropHint != null) _dropHint.text = $"({keyLabel}) to drop";
        }

        public void SetWeaponPrompt(string mode, string keyLabel = "LMB")
        {
            SetVisible(_shootGun, mode == "Gun");
            SetVisible(_shootSling, mode == "Slingshot");
            SetVisible(_batonUse, mode == "Baton");
            SetVisible(_throwDynamite, mode == "Grenade");
            SetVisible(_blastBook, mode == "Book");

            if (_shootGun != null) _shootGun.text = $"({keyLabel}) = Shoot";
            if (_shootSling != null) _shootSling.text = $"({keyLabel}) = Shoot";
            if (_batonUse != null) _batonUse.text = $"({keyLabel}) = Attack";
            if (_throwDynamite != null) _throwDynamite.text = $"({keyLabel}) = Throw";
            if (_blastBook != null) _blastBook.text = $"({keyLabel}) = Target";
        }

        public void SetAmmoUI(bool showContainer, int count)
        {
            SetVisible(_ammoUI, showContainer);
            SetVisible(_ammo1, showContainer && count >= 1);
            SetVisible(_ammo2, showContainer && count >= 2);
        }

        public void SetStoneUI(int count)
        {
            SetVisible(_stone1, count >= 1);
            SetVisible(_stone2, count >= 2);
            SetVisible(_stone3, count >= 3);
        }

        public void SetLockpickPresence(bool visible) => SetVisible(_lockPickPresence, visible);
        public void SetLockpickActiveUI(bool visible, float progress01)
        {
            SetVisible(_holdEPickLockHint, visible);
            SetVisible(_lockPickRelated, visible);
            if (_lockpickMeterFill != null)
                _lockpickMeterFill.style.width = Length.Percent(Mathf.Clamp01(progress01) * 100f);
        }

        public void SetBearTrapUI(bool visible, float progress01)
        {
            SetVisible(_removeBearTrap, visible);
            if (_bearTrapFill != null)
                _bearTrapFill.style.width = Length.Percent(Mathf.Clamp01(progress01) * 100f);
        }

        public void SetItemHighlight(string text)
        {
            if (_itemHighlightText == null) return;
            bool show = !string.IsNullOrEmpty(text);
            SetVisible(_itemHighlightText, show);
            if (show) _itemHighlightText.text = text;
        }

        public void SetNeedHint(string text)
        {
            if (_needHintText == null) return;
            bool show = !string.IsNullOrEmpty(text);
            SetVisible(_needHintText, show);
            if (show) _needHintText.text = text;
        }

        public void SetGrannyGoneText(string text)
        {
            if (_grannyGoneText == null) return;
            bool show = !string.IsNullOrEmpty(text);
            SetVisible(_grannyGoneText, show);
            if (show) _grannyGoneText.text = text;
        }

        public void SetGrandpaGoneText(string text)
        {
            if (_grandpaGoneText == null) return;
            bool show = !string.IsNullOrEmpty(text);
            SetVisible(_grandpaGoneText, show);
            if (show) _grandpaGoneText.text = text;
        }

        public void SetPaperCodeUI(bool visible, string code)
        {
            SetVisible(_paperPanel, visible);
            if (_paperText != null && !string.IsNullOrEmpty(code)) _paperText.text = code;
        }

        public void SetTicketUI(bool normal, bool intense)
        {
            SetVisible(_ticketNormal, normal);
            SetVisible(_ticketIntense, intense);
        }

        public void SetBedButton(bool visible, bool isSofa, Action onClick)
        {
            ActiveBedExitCallback = visible ? onClick : null;
            SetVisible(_bedActionBtn, visible);
            if (_bedActionBtn != null && visible)
            {
                Sprite s = isSofa ? sofaHideSprite : bedHideSprite;
                if (s != null) _bedActionBtn.style.backgroundImage = new StyleBackground(s);
            }
        }

        public void SetPauseMenuVisible(bool visible)
        {
            SetVisible(_pauseMenu, visible);
            if (!visible)
            {
                SetVisible(_keybindMenu, false);
                SetVisible(_areYouSureQuit, false);
                SetVisible(_areYouSureRestart, false);
            }
            else
            {
                SetVisible(_gameInfoOverlay, false);
                _standaloneInfoVisible = false;
                RefreshGameInfoStats();
            }
        }

        public void ToggleStandaloneGameInfo()
        {
            _standaloneInfoVisible = !_standaloneInfoVisible;
            if (_standaloneInfoVisible) RefreshGameInfoStats();
            SetVisible(_gameInfoOverlay, _standaloneInfoVisible);
        }

        public void SetStandaloneGameInfoVisible(bool visible)
        {
            _standaloneInfoVisible = visible;
            if (visible) RefreshGameInfoStats();
            SetVisible(_gameInfoOverlay, visible);
        }

        public bool IsSubModalOpen()
        {
            return (_keybindMenu != null && !_keybindMenu.ClassListContains("hidden")) ||
                   (_areYouSureQuit != null && !_areYouSureQuit.ClassListContains("hidden")) ||
                   (_areYouSureRestart != null && !_areYouSureRestart.ClassListContains("hidden"));
        }

        public void BackToPauseFromSubModal()
        {
            if (KeyBindRef != null) KeyBindRef.WaitingForKey = false;
            SetVisible(_keybindMenu, false);
            SetVisible(_areYouSureQuit, false);
            SetVisible(_areYouSureRestart, false);
            SetVisible(_pauseMenu, true);
        }

        public void UpdateKeybindUI(string actionTitle, string keyLabel, bool waitingForEnter)
        {
            if (_kbActionTitle != null) _kbActionTitle.text = actionTitle;
            if (_kbRebindBtn != null) _kbRebindBtn.text = keyLabel;
            SetVisible(_kbSaveEnterText, waitingForEnter);
        }

        public void ApplyNightmareHUDTheme(bool nightmare)
        {
            Sprite lpSpr = nightmare ? nightmareLockpickSprite : normalLockpickSprite;
            Sprite ppSpr = nightmare ? nightmarePaperSprite : normalPaperSprite;
            Sprite tkSpr = nightmare ? nightmareTicketSprite : normalTicketSprite;
            if (_lockPickPresence != null && lpSpr != null)
                _lockPickPresence.style.backgroundImage = new StyleBackground(lpSpr);
            if (_paperPanel != null && ppSpr != null)
                _paperPanel.style.backgroundImage = new StyleBackground(ppSpr);
            if (_ticketNormal != null && tkSpr != null)
                _ticketNormal.style.backgroundImage = new StyleBackground(tkSpr);

            string activeSkin = PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default");
            Sprite stoneSpr = activeSkin switch
            {
                "Lava" => stoneLavaSprite,
                "Ice" => stoneIceSprite,
                "Magenta" => stonePowerSprite,
                _ => stoneNormalSprite
            };
            if (stoneSpr != null)
            {
                if (_stone1 != null) _stone1.style.backgroundImage = new StyleBackground(stoneSpr);
                if (_stone2 != null) _stone2.style.backgroundImage = new StyleBackground(stoneSpr);
                if (_stone3 != null) _stone3.style.backgroundImage = new StyleBackground(stoneSpr);
            }
        }

        public void RefreshGameInfoStats()
        {
            string[] diffs = { "Easy", "Normal", "Hard", "Extreme", "Impossible" };
            int d = DifficultyLevel.Current;
            string diffStr = "Difficulty : " + diffs[d];

            bool grannyOn = GameSettingsKeys.GetBool(GameSettingsKeys.GrannyEnabled, true);
            bool sling = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockGrannyWP, false) &&
                         GameSettingsKeys.GetBool(GameSettingsKeys.GrannyWeapon, false);
            string grannyStr = !grannyOn ? "Granny : Off" : (sling ? "Granny : On (Slingshot)" : "Granny : On");

            bool grandpaOn = GameSettingsKeys.GetBool(GameSettingsKeys.GrandpaEnabled, true);
            string grandpaStr = grandpaOn ? "Grandpa : On (Shotgun)" : "Grandpa : Off";

            string slendrinaStr = GameSettingsKeys.GetBool(GameSettingsKeys.SlendrinaEnabled, true) ? "Slendrina : On" : "Slendrina : Off";

            bool seed = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockSeedSystem, false) &&
                        GameSettingsKeys.GetBool(GameSettingsKeys.SeedSystemEnabled, false);
            int p = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.PresetChooser, 1), 1, 6);
            string[] presetWords = { "One", "Two", "Three", "Four", "Five", "Six" };
            string presetStr = seed ? $"Seed : {PlayerPrefs.GetInt(GameSettingsKeys.GameSeed, 0)}" : $"Preset : {presetWords[p - 1]}";

            bool extras = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockExtras, false) &&
                          GameSettingsKeys.GetBool(GameSettingsKeys.ExtrasEnabled, false);
            string extrasStr = extras ? "Extras : On" : "Extras : Off";

            SetText(_statDiff, diffStr);
            SetText(_statGranny, grannyStr);
            SetText(_statGrandpa, grandpaStr);
            SetText(_statSlendrina, slendrinaStr);
            SetText(_statPreset, presetStr);
            SetText(_statExtras, extrasStr);

            SetText(_vStatDiff, diffStr);
            SetText(_vStatGranny, grannyStr);
            SetText(_vStatGrandpa, grandpaStr);
            SetText(_vStatSlendrina, slendrinaStr);
            SetText(_vStatPreset, presetStr);
            SetText(_vStatExtras, extrasStr);
        }

        private static void SetText(Label lbl, string txt)
        {
            if (lbl != null) lbl.text = txt;
        }

        private static void SetVisible(VisualElement el, bool visible)
        {
            if (el == null) return;
            if (visible) el.RemoveFromClassList("hidden");
            else el.AddToClassList("hidden");
        }
    }
}
