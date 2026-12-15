using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Granny3OSP.UI
{
    /// <summary>
    /// UI Toolkit controller for the Main Menu scene, faithfully preserving the original layout,
    /// sprites, fonts, options, visuals, shop, capsule skins, achievements, and seed panels.
    /// </summary>
    public class MenuUIController : MonoBehaviour
    {
        public static MenuUIController Instance { get; private set; }

        [Header("UI Toolkit Document")]
        public UIDocument uiDocument;

        [Header("Dynamic Sprites")]
        public Sprite[] outlineExampleSprites;
        public Sprite[] achievementSprites;

        private VisualElement _root;
        private VisualElement _logoContainer;
        private VisualElement _firstPart;
        private VisualElement _secondPart;
        private VisualElement _partVisuals;
        private VisualElement _loadItUpPart;
        private VisualElement _thirdPart;
        private VisualElement _shopPanel;
        private VisualElement _shopItemSkins;
        private VisualElement _inventorySkins;
        private VisualElement _proMenu;
        private VisualElement _gameJoltModal;
        private VisualElement _blackFade;

        // Options widgets
        private Toggle _optSlendrina, _optGranny, _optGrandpa, _optMusic, _optSmooth;
        private Toggle _optNM, _optGrannyWP, _optSeed, _optExtras, _optRandomSeed;
        private Slider _diffSlider, _volumeSlider, _versionSlider, _presetSlider;
        private Label _diffText, _verText, _presetText, _diffBoxTitle, _diffBoxDesc;
        private Label _nothingUnlockedText, _optionsTooltip, _saveEnterSeed;
        private VisualElement _versionContainer, _presetContainer, _seedStuff;
        private VisualElement _wrapGrannyWP, _wrapSeed, _wrapExtras;
        private TextField _seedInput;

        // Visuals widgets
        private Slider _outlineSlider, _fovSlider, _qualitySlider;
        private Label _outlineText, _fovText, _qualityText, _visualsTooltip;
        private VisualElement _outlinePreview;
        private Toggle _optFog, _optVsync, _optLimping, _optRealtimeLights, _optImageEffects;
        private Toggle _optColorGrading, _optMotionBlur, _optDOF, _optChaseEffect, _optAO, _optBloom, _optOcclu;
        private VisualElement _activePanel;

        // Loading / Shop / Achievements / Gacha widgets
        private Label _loadingText, _coinCountText, _capsuleCoinCountText, _shopCounterText, _notEnoughCoinsText, _capsuleNotEnoughCoinsText;
        private VisualElement _shopList1, _shopList2;
        private Button _shopArrowBack, _shopArrowNext;
        private VisualElement _coverGrannyWP, _coverExtras, _coverSeed, _coverNM, _coverIMP, _coverVer;

        private Label _gotNewItemText, _indMagenta, _indIcy, _indLava;
        private Toggle _togMagenta, _togIce, _togLava, _togDefault;

        private VisualElement _achievementsContainer;
        private Label _proCounterText, _routeAchNotice, _gjNameLabel;
        private Button _proArrowBack, _proArrowNext;

        private TextField _gjUserField, _gjTokenField;
        private Toggle _gjRememberToggle, _gjShowTokenToggle;
        private Label _gjErrorText;

        private bool _uiBound;
        private int _shopPage = 1;
        private int _achPage = 1;

        public MainMenu MainMenuRef { get; set; }
        public CounterShop CounterShopRef { get; set; }
        public CounterPro CounterProRef { get; set; }
        public ColorToyCapsule CapsuleRef { get; set; }
        public Menu_Seed SeedRef { get; set; }
        public GameJoltMenu GameJoltRef { get; set; }

        public struct AchievementEntry
        {
            public string PrefKey;
            public string Title;
            public string Description;
            public string SpriteName;
        }

        private static readonly AchievementEntry[] AllAchievements = new AchievementEntry[]
        {
            // Page 1 (11)
            new AchievementEntry { PrefKey = "HARD_Escape", Title = "Into the forest", Description = "escape on hard for the first time", SpriteName = "Ach_1" },
            new AchievementEntry { PrefKey = "HARD_Both", Title = "Bye mansion", Description = "escape on hard with both grandparents", SpriteName = "Ach_2" },
            new AchievementEntry { PrefKey = "AllRoutes", Title = "Might aswell do extra", Description = "escape with all escape routes unlocked", SpriteName = "Ach_3" },
            new AchievementEntry { PrefKey = "EXTREME_Escape", Title = "Big house", Description = "escape on extreme for the first time", SpriteName = "Ach_12" },
            new AchievementEntry { PrefKey = "EXTREME_Gate", Title = "I like walking", Description = "escape on extreme through the gate", SpriteName = "Ach_5" },
            new AchievementEntry { PrefKey = "EXTREME_Train", Title = "Stealing or self defense", Description = "escape on extreme with the train", SpriteName = "Ach_6" },
            new AchievementEntry { PrefKey = "EXTREME_Balloon", Title = "Cold air", Description = "escape on extreme with the hot air balloon", SpriteName = "Ach_4" },
            new AchievementEntry { PrefKey = "EXTREME_Submarine", Title = "Painful dive", Description = "escape on extreme with the submarine", SpriteName = "Ach_13" },
            new AchievementEntry { PrefKey = "EXTREME_NoDying", Title = "Not even one day", Description = "escape on extreme without dying", SpriteName = "Ach_7" },
            new AchievementEntry { PrefKey = "EXTREME_Slingy", Title = "Dodge 'em", Description = "escape on extreme with granny's slingshot on", SpriteName = "Ach_14" },
            new AchievementEntry { PrefKey = "EX_Kirky", Title = "Quite kirky", Description = "shoot the alligator with the shotgun 6 times while the train is available; then, escape through the gate while being chased by both grandparents on extreme", SpriteName = "Ach_15" },
            // Page 2 (11)
            new AchievementEntry { PrefKey = "EX_NoKilling", Title = "Passive", Description = "escape on extreme without killing anyone", SpriteName = "Ach_16" },
            new AchievementEntry { PrefKey = "EX_NoAlarm", Title = "No screams", Description = "escape on extreme without alerting the ticket robot", SpriteName = "Ach_17" },
            new AchievementEntry { PrefKey = "EX_AllRoutesExtras", Title = "Victimhood no longer", Description = "unlock all escape routes on extreme (extras)", SpriteName = "Ach_18" },
            new AchievementEntry { PrefKey = "IMP_Escape", Title = "Heart of a champ", Description = "escape on impossible for the first time", SpriteName = "Ach_8" },
            new AchievementEntry { PrefKey = "IMP_Gate", Title = "Land of darkness", Description = "escape on impossible through the gate", SpriteName = "Ach_20" },
            new AchievementEntry { PrefKey = "IMP_Train", Title = "Rusty subway", Description = "escape on impossible with the train", SpriteName = "Ach_21" },
            new AchievementEntry { PrefKey = "IMP_Balloon", Title = "Aerial madness", Description = "escape on impossible with the hot air balloon", SpriteName = "Ach_22" },
            new AchievementEntry { PrefKey = "IMP_Submarine", Title = "Mere skirmish", Description = "escape on impossible with the submarine", SpriteName = "Ach_23" },
            new AchievementEntry { PrefKey = "IMP_NoDying", Title = "Plow through", Description = "escape on impossible without dying", SpriteName = "Ach_9" },
            new AchievementEntry { PrefKey = "IMP_Seed", Title = "Funsies", Description = "escape on impossible with the seed system on", SpriteName = "Ach_10" },
            new AchievementEntry { PrefKey = "IMP_AllRoutes", Title = "I own you", Description = "escape on impossible with all escape routes unlocked", SpriteName = "Ach_11" },
        };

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
            if (uiDocument == null)
                uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null)
                uiDocument = gameObject.AddComponent<UIDocument>();

            if (uiDocument.panelSettings == null)
            {
                var ps = Resources.Load<PanelSettings>("UI/OSPPanelSettings");
                if (ps != null) uiDocument.panelSettings = ps;
            }
            if (uiDocument.visualTreeAsset == null)
            {
                var vta = Resources.Load<VisualTreeAsset>("UI/Layouts/MainMenu");
                if (vta != null) uiDocument.visualTreeAsset = vta;
            }
        }

        public void BindUI()
        {
            if (uiDocument == null) return;
            _root = uiDocument.rootVisualElement;
            if (_root == null || _uiBound) return;
            _uiBound = true;

            _logoContainer = _root.Q<VisualElement>("GrannyLogoChapterThree");
            _firstPart = _root.Q<VisualElement>("FirstPart");
            _secondPart = _root.Q<VisualElement>("SecondPart");
            _partVisuals = _root.Q<VisualElement>("PartVisuals");
            _loadItUpPart = _root.Q<VisualElement>("LoadItUpPart");
            _thirdPart = _root.Q<VisualElement>("ThirdPart");
            _shopPanel = _root.Q<VisualElement>("Shop");
            _shopItemSkins = _root.Q<VisualElement>("ShopItemSkins");
            _inventorySkins = _root.Q<VisualElement>("InventorySkins");
            _proMenu = _root.Q<VisualElement>("ProMenu");
            _gameJoltModal = _root.Q<VisualElement>("GameJoltModal");
            _blackFade = _root.Q<VisualElement>("BlackFade");

            // FirstPart buttons
            RegisterClick("PlayB", () => { MainMenuRef?.OnClickSound(); MainMenuRef?.OnClickPlay(); });
            RegisterClick("QuitB", () => { MainMenuRef?.OnClickSound(); MainMenuRef?.OnApplicationQuit(); });
            RegisterClick("ShopB", OpenShop);
            RegisterClick("Pro", OpenAchievements);
            RegisterClick("GameJolt", OpenGameJoltModal);

            // Options bindings
            _optSlendrina = _root.Q<Toggle>("Option_Slendrina");
            _optGranny = _root.Q<Toggle>("Option_Granny");
            _optGrandpa = _root.Q<Toggle>("Option_Grandpa");
            _optMusic = _root.Q<Toggle>("Option_Music");
            _optSmooth = _root.Q<Toggle>("Option_SmoothM");
            _optNM = _root.Q<Toggle>("Option_NM");
            _optGrannyWP = _root.Q<Toggle>("Option_GrannyWP");
            _optSeed = _root.Q<Toggle>("Option_VarietyItems");
            _optExtras = _root.Q<Toggle>("Option_Extras");
            _optRandomSeed = _root.Q<Toggle>("Option_RandomSeed");
            _wrapGrannyWP = _root.Q<VisualElement>("Wrap_GrannyWP");
            _wrapSeed = _root.Q<VisualElement>("Wrap_Seed");
            _wrapExtras = _root.Q<VisualElement>("Wrap_Extras");

            _diffSlider = _root.Q<Slider>("DiffSlider");
            _volumeSlider = _root.Q<Slider>("VolumeSlider");
            _versionSlider = _root.Q<Slider>("VersionSlider");
            _presetSlider = _root.Q<Slider>("PresetSlider");
            _diffText = _root.Q<Label>("Diff_Text");
            _verText = _root.Q<Label>("Ver_Text");
            _presetText = _root.Q<Label>("Preset_Text");
            _diffBoxTitle = _root.Q<Label>("DiffBoxTitle");
            _diffBoxDesc = _root.Q<Label>("DiffBoxDesc");
            _nothingUnlockedText = _root.Q<Label>("NothingUnlockedText");
            _optionsTooltip = _root.Q<Label>("OptionsTooltip");
            _saveEnterSeed = _root.Q<Label>("SaveEnterSeed");
            _versionContainer = _root.Q<VisualElement>("VersionSliderContainer");
            _presetContainer = _root.Q<VisualElement>("PresetSliderContainer");
            _seedStuff = _root.Q<VisualElement>("SeedSystemStuff");
            _seedInput = _root.Q<TextField>("TypeSeed");

            RegisterClick("Visuals", () => { MainMenuRef?.OnClickSound(); ShowOnlyPanel(_partVisuals, keepLogo: false); });
            RegisterClick("OptionsBackB", () => { MainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, keepLogo: true); });
            RegisterClick("ContinueB", () =>
            {
                MainMenuRef?.OnClickSound();
                if (_optSeed != null && _optSeed.value && _optRandomSeed != null && !_optRandomSeed.value)
                    SaveSeedInput();
                ShowOnlyPanel(_loadItUpPart, keepLogo: false);
            });
            RegisterClick("VisualsBackB", () => { MainMenuRef?.OnClickSound(); ShowOnlyPanel(_secondPart, keepLogo: false); });
            RegisterClick("TipsBackB", () => { MainMenuRef?.OnClickSound(); ShowOnlyPanel(_secondPart, keepLogo: false); });
            RegisterClick("TipsContinueB", () => { MainMenuRef?.OnClickSound(); MainMenuRef?.PlayLoad(); });

            // Visuals widgets
            _outlineSlider = _root.Q<Slider>("OutlinesS");
            _fovSlider = _root.Q<Slider>("FOVSlider");
            _qualitySlider = _root.Q<Slider>("QualitySlider");
            _outlineText = _root.Q<Label>("Outline_Text");
            _fovText = _root.Q<Label>("FOV_Text");
            _qualityText = _root.Q<Label>("Quality_Text");
            _visualsTooltip = _root.Q<Label>("VisualsTooltip");
            _outlinePreview = _root.Q<VisualElement>("OutlinePreview");

            _optFog = _root.Q<Toggle>("Option_Fog");
            _optVsync = _root.Q<Toggle>("Option_Vsync");
            _optLimping = _root.Q<Toggle>("Option_Limping");
            _optRealtimeLights = _root.Q<Toggle>("Option_RealtimeLights");
            _optImageEffects = _root.Q<Toggle>("Option_ImageEffects");
            _optColorGrading = _root.Q<Toggle>("Option_ColorGrading");
            _optMotionBlur = _root.Q<Toggle>("Option_MotionBlur");
            _optDOF = _root.Q<Toggle>("Option_DOF");
            _optChaseEffect = _root.Q<Toggle>("Option_ChaseEffect");
            _optAO = _root.Q<Toggle>("Option_AmbientOcc");
            _optBloom = _root.Q<Toggle>("Option_Bloom");
            _optOcclu = _root.Q<Toggle>("Option_Occlu");

            // Loading / Shop / Capsule / Inventory / Achievements
            _loadingText = _root.Q<Label>("LoadingT");
            _coinCountText = _root.Q<Label>("CountCoins");
            _capsuleCoinCountText = _root.Q<Label>("CapsuleCountCoins");
            _shopCounterText = _root.Q<Label>("ListCounterShop");
            _notEnoughCoinsText = _root.Q<Label>("NotEnoughCoinsWarning");
            _capsuleNotEnoughCoinsText = _root.Q<Label>("CapsuleNotEnoughWarning");
            _shopList1 = _root.Q<VisualElement>("ShopList1");
            _shopList2 = _root.Q<VisualElement>("ShopList2");
            _shopArrowBack = _root.Q<Button>("ShopArrowBack");
            _shopArrowNext = _root.Q<Button>("ShopArrowNext");

            _coverGrannyWP = _root.Q<VisualElement>("CoverGrannyWP");
            _coverExtras = _root.Q<VisualElement>("CoverExtras");
            _coverSeed = _root.Q<VisualElement>("CoverSeed");
            _coverNM = _root.Q<VisualElement>("CoverNM");
            _coverIMP = _root.Q<VisualElement>("CoverIMP");
            _coverVer = _root.Q<VisualElement>("CoverVer");

            RegisterClick("ShopBackB", () => { MainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, keepLogo: true); });
            RegisterClick("ShopArrowBack", () => { MainMenuRef?.OnClickSound(); SetShopPage(1); });
            RegisterClick("ShopArrowNext", () => { MainMenuRef?.OnClickSound(); SetShopPage(2); });

            RegisterClick("BuyGRWP", () => BuyProduct(GameSettingsKeys.UnlockGrannyWP, 6));
            RegisterClick("BuyEX", () => BuyProduct(GameSettingsKeys.UnlockExtras, 10));
            RegisterClick("BuySEED", () => BuyProduct(GameSettingsKeys.UnlockSeedSystem, 12));
            RegisterClick("BuyNM", () => BuyProduct(GameSettingsKeys.UnlockNightmare, 3));
            RegisterClick("BuyIMP", () => BuyProduct(GameSettingsKeys.UnlockImpossible, 7));
            RegisterClick("BuyVER", () => BuyProduct(GameSettingsKeys.UnlockVersionControl, 8));

            RegisterClick("ButtonToyCapsule", () =>
            {
                MainMenuRef?.OnClickSound();
                _gotNewItemText?.AddToClassList("hidden");
                _capsuleNotEnoughCoinsText?.AddToClassList("hidden");
                RefreshShopUI();
                ShowOnlyPanel(_shopItemSkins, keepLogo: false);
                PlayCameraAnimation("CamMovementToyCapsule");
            });

            _gotNewItemText = _root.Q<Label>("GotNewItemText");
            _indMagenta = _root.Q<Label>("IndicatorAmountMagenta");
            _indIcy = _root.Q<Label>("IndicatorAmountIcy");
            _indLava = _root.Q<Label>("IndicatorAmountLava");
            _togMagenta = _root.Q<Toggle>("OptionMagenta");
            _togIce = _root.Q<Toggle>("OptionIce");
            _togLava = _root.Q<Toggle>("OptionLava");
            _togDefault = _root.Q<Toggle>("OptionDefault");

            RegisterClick("CapsuleBackB", () =>
            {
                MainMenuRef?.OnClickSound();
                PlayCameraAnimation("CamMovement");
                ShowOnlyPanel(_shopPanel, keepLogo: false);
                RefreshShopUI();
            });
            RegisterClick("InventoryB", () =>
            {
                MainMenuRef?.OnClickSound();
                ShowOnlyPanel(_inventorySkins, keepLogo: false);
                RefreshInventorySkinsUI();
            });
            RegisterClick("InvBackB", () =>
            {
                MainMenuRef?.OnClickSound();
                ShowOnlyPanel(_shopItemSkins, keepLogo: false);
            });
            RegisterClick("InsertCoinB", () => CapsuleRef?.AttemptInsertCoin());

            // Skin selection toggles
            BindSkinToggle(_togDefault, "Default");
            BindSkinToggle(_togMagenta, "Magenta");
            BindSkinToggle(_togIce, "Ice");
            BindSkinToggle(_togLava, "Lava");

            // Achievements
            _achievementsContainer = _root.Q<VisualElement>("AchievementsContainer");
            _proCounterText = _root.Q<Label>("ListCounterPro");
            _routeAchNotice = _root.Q<Label>("RouteAchievementsNotice");
            _proArrowBack = _root.Q<Button>("ProArrowBack");
            _proArrowNext = _root.Q<Button>("ProArrowNext");
            RegisterClick("ProBackB", () => { MainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, keepLogo: true); });
            RegisterClick("ProArrowBack", () => { MainMenuRef?.OnClickSound(); SetAchievementPage(1); });
            RegisterClick("ProArrowNext", () => { MainMenuRef?.OnClickSound(); SetAchievementPage(2); });

            // GameJolt Modal
            _gjNameLabel = _root.Q<Label>("GameJoltName");
            _gjUserField = _root.Q<TextField>("GJUsernameField");
            _gjTokenField = _root.Q<TextField>("GJTokenField");
            _gjRememberToggle = _root.Q<Toggle>("GJRememberToggle");
            _gjShowTokenToggle = _root.Q<Toggle>("GJShowTokenToggle");
            _gjErrorText = _root.Q<Label>("GJErrorText");
            RegisterClick("GJCancelBtn", () => { MainMenuRef?.OnClickSound(); ShowOnlyPanel(_firstPart, keepLogo: true); });
            RegisterClick("GJCreateAccountBtn", () => { MainMenuRef?.OnClickSound(); Application.OpenURL("https://gamejolt.com/join"); });
            RegisterClick("GJSignInBtn", HandleGameJoltSignIn);
            if (_gjShowTokenToggle != null && _gjTokenField != null)
            {
                _gjShowTokenToggle.RegisterValueChangedCallback(evt =>
                {
                    _gjTokenField.isPasswordField = !evt.newValue;
                });
            }

            BindOptionCallbacks();
            BindTooltips();
            RefreshAllFromPrefs();
            ShowOnlyPanel(_firstPart, keepLogo: true);
        }

        private void RegisterClick(string btnName, Action callback)
        {
            var btn = _root.Q<Button>(btnName);
            if (btn != null)
                btn.clicked += callback;
        }

        private void BindOptionCallbacks()
        {
            BindBoolToggle(_optSlendrina, GameSettingsKeys.SlendrinaEnabled, true, () => MainMenuRef?.SyncPreviewCharacters());
            BindBoolToggle(_optGranny, GameSettingsKeys.GrannyEnabled, true, () => MainMenuRef?.SyncPreviewCharacters());
            BindBoolToggle(_optGrandpa, GameSettingsKeys.GrandpaEnabled, true, () => MainMenuRef?.SyncPreviewCharacters());
            BindBoolToggle(_optMusic, GameSettingsKeys.MusicEnabled, true, () => MainMenuRef?.ApplyAudioSettings());
            BindBoolToggle(_optSmooth, GameSettingsKeys.SmoothMovement, true, null);
            BindBoolToggle(_optNM, GameSettingsKeys.NightmareMode, false, () => MainMenuRef?.ApplyNightmareVisuals());
            BindBoolToggle(_optGrannyWP, GameSettingsKeys.GrannyWeapon, false, () => MainMenuRef?.SyncPreviewCharacters());
            BindBoolToggle(_optExtras, GameSettingsKeys.ExtrasEnabled, false, null);
            BindBoolToggle(_optSeed, GameSettingsKeys.SeedSystemEnabled, false, RefreshSeedAndPresetVisibility);
            BindBoolToggle(_optRandomSeed, GameSettingsKeys.RandomSeed, true, RefreshSeedInputState);

            BindBoolToggle(_optFog, GameSettingsKeys.FogEnabled, true, () => MainMenuRef?.ApplyVisualSettings());
            BindBoolToggle(_optVsync, GameSettingsKeys.VSync, true, () => MainMenuRef?.ApplyVisualSettings());
            BindBoolToggle(_optLimping, GameSettingsKeys.LimpingEnabled, true, null);
            BindBoolToggle(_optRealtimeLights, GameSettingsKeys.RealtimeLights, true, () => MainMenuRef?.ApplyVisualSettings());

            if (_optImageEffects != null)
            {
                _optImageEffects.RegisterValueChangedCallback(evt =>
                {
                    GameSettingsKeys.SetBool("ImageEffects", evt.newValue);
                    MainMenuRef?.OnClickSound();
                    MainMenuRef?.ApplyPostProcessingSettings();
                });
            }

            BindBoolToggle(_optColorGrading, GameSettingsKeys.EffectColorGrading, true, () => MainMenuRef?.ApplyPostProcessingSettings());
            BindBoolToggle(_optMotionBlur, GameSettingsKeys.EffectMotionBlur, false, () => MainMenuRef?.ApplyPostProcessingSettings());
            BindBoolToggle(_optDOF, GameSettingsKeys.EffectDepthOfField, false, () => MainMenuRef?.ApplyPostProcessingSettings());
            BindBoolToggle(_optChaseEffect, GameSettingsKeys.EffectChase, true, () => MainMenuRef?.ApplyPostProcessingSettings());
            BindBoolToggle(_optAO, GameSettingsKeys.EffectAmbientOcclusion, true, () => MainMenuRef?.ApplyPostProcessingSettings());
            BindBoolToggle(_optBloom, GameSettingsKeys.EffectBloom, false, () => MainMenuRef?.ApplyPostProcessingSettings());
            BindBoolToggle(_optOcclu, GameSettingsKeys.OcclusionCulling, true, () => MainMenuRef?.ApplyVisualSettings());

            BindIntSlider(_diffSlider, GameSettingsKeys.Difficulty, 1, UpdateDifficultyDisplay);

            if (_volumeSlider != null)
            {
                _volumeSlider.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat(GameSettingsKeys.Volume, evt.newValue);
                    MainMenuRef?.ApplyAudioSettings();
                });
            }

            BindIntSlider(_versionSlider, GameSettingsKeys.GameVersion, 2, UpdateVersionDisplay);
            BindIntSlider(_presetSlider, GameSettingsKeys.Preset, 0, UpdatePresetDisplay);
            BindIntSlider(_outlineSlider, GameSettingsKeys.Outlines, 0, UpdateOutlineDisplay);
            BindIntSlider(_fovSlider, GameSettingsKeys.FOV, 1, UpdateFovDisplay, asFloat: true);
            BindIntSlider(_qualitySlider, GameSettingsKeys.Quality, 2, val =>
            {
                UpdateQualityDisplay(val);
                MainMenuRef?.ApplyVisualSettings();
            });

            if (_seedInput != null)
            {
                _seedInput.RegisterValueChangedCallback(evt =>
                {
                    if (_saveEnterSeed != null) _saveEnterSeed.RemoveFromClassList("hidden");
                });
                _seedInput.RegisterCallback<KeyDownEvent>(evt =>
                {
                    if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                        SaveSeedInput();
                });
                _seedInput.RegisterCallback<BlurEvent>(_ => SaveSeedInput());
            }
        }

        private void BindIntSlider(Slider slider, string prefKey, int defaultVal, Action<int> onChanged, bool asFloat = false)
        {
            if (slider == null) return;
            slider.RegisterValueChangedCallback(evt =>
            {
                int val = Mathf.RoundToInt(evt.newValue);
                int prev = Mathf.RoundToInt(evt.previousValue);
                int stored = asFloat
                    ? Mathf.RoundToInt(PlayerPrefs.GetFloat(prefKey, defaultVal))
                    : PlayerPrefs.GetInt(prefKey, defaultVal);

                if (val == prev && val == stored)
                    return;

                if (asFloat) PlayerPrefs.SetFloat(prefKey, val);
                else PlayerPrefs.SetInt(prefKey, val);
                PlayerPrefs.Save();

                MainMenuRef?.OnClickSound();
                onChanged?.Invoke(val);
            });
            slider.RegisterCallback<PointerCaptureOutEvent>(_ =>
            {
                slider.SetValueWithoutNotify(Mathf.RoundToInt(slider.value));
            });
        }

        private void BindBoolToggle(Toggle toggle, string prefKey, bool defaultVal, Action onChanged)
        {
            if (toggle == null) return;
            toggle.RegisterValueChangedCallback(evt =>
            {
                GameSettingsKeys.SetBool(prefKey, evt.newValue);
                MainMenuRef?.OnClickSound();
                onChanged?.Invoke();
            });
        }

        private void BindTooltips()
        {
            const string seedTip = "Item Seed System: Replaces the Item Presets with a seed-based generator that gives players random item spawns.";
            const string extrasTip = "Extras: Enables new locations to explore including a new escape route. This new feature also comes with new objects, puzzles and new obstacles.";
            const string slingTip = "Granny with Slingshot: Replaces Granny's bat with a slingshot so she can shoot stones at you from afar.";
            const string occluTip = "Occlusion Culling: Improves performance for certain devices. If you experience more lag with this on, turn it off.";
            const string ieTip = "Image Effects adds special post-processing effects like Ambient occlusion, Chromatic Aberration (Adrenaline effect), Bloom, Motion Blur, and Color Grading.";

            AttachHoverTooltip(_optSeed, _optionsTooltip, seedTip);
            AttachHoverTooltip(_root.Q<VisualElement>("WarnSeed"), _optionsTooltip, seedTip);
            AttachHoverTooltip(_optExtras, _optionsTooltip, extrasTip);
            AttachHoverTooltip(_root.Q<VisualElement>("WarnExtras"), _optionsTooltip, extrasTip);
            AttachHoverTooltip(_optGrannyWP, _optionsTooltip, slingTip);
            AttachHoverTooltip(_root.Q<VisualElement>("WarnGrannyWP"), _optionsTooltip, slingTip);

            AttachHoverTooltip(_outlineSlider, _visualsTooltip,
                "Outlines: Adds visibility outlines around interactive objects.");
            AttachHoverTooltip(_fovSlider, _visualsTooltip,
                "FOV (Field of View) is how much of the game you can see on your screen at once. A higher FOV lets you see more things, but can make it look more stretched.");
            AttachHoverTooltip(_qualitySlider, _visualsTooltip,
                "Texture quality controls how clear or blurry surfaces look in a game. Higher quality means sharper details, while lower quality makes the game have better performance.");
            AttachHoverTooltip(_optFog, _visualsTooltip,
                "Ground Fog: Enables atmospheric ground fog around the yard and exterior.");
            AttachHoverTooltip(_optVsync, _visualsTooltip,
                "V-Sync (Vertical Sync) prevents screen tearing by matching the game's frame rate to your screen's refresh rate.");
            AttachHoverTooltip(_optLimping, _visualsTooltip,
                "Limping: Enables limping camera/movement feedback.");
            AttachHoverTooltip(_optRealtimeLights, _visualsTooltip,
                "A detail that adds light sources in all parts of the house.");
            AttachHoverTooltip(_optOcclu, _visualsTooltip, occluTip);
            AttachHoverTooltip(_root.Q<VisualElement>("WarnOcclu"), _visualsTooltip, occluTip);
            AttachHoverTooltip(_optImageEffects, _visualsTooltip, ieTip);
            AttachHoverTooltip(_optAO, _visualsTooltip, ieTip);
            AttachHoverTooltip(_optColorGrading, _visualsTooltip, ieTip);
            AttachHoverTooltip(_optMotionBlur, _visualsTooltip, ieTip);
            AttachHoverTooltip(_optDOF, _visualsTooltip, ieTip);
            AttachHoverTooltip(_optChaseEffect, _visualsTooltip, ieTip);
            AttachHoverTooltip(_optBloom, _visualsTooltip, ieTip);
        }

        private void SaveSeedInput()
        {
            if (_seedInput == null) return;
            if (int.TryParse(_seedInput.value, out int parsed))
                PlayerPrefs.SetInt(GameSettingsKeys.GameSeed, parsed);
            else
                PlayerPrefs.SetInt(GameSettingsKeys.GameSeed, (_seedInput.value ?? "0").GetHashCode());
            PlayerPrefs.Save();
            if (_saveEnterSeed != null) _saveEnterSeed.AddToClassList("hidden");
        }

        public void HandleEscapeBack()
        {
            if (!_uiBound) return;
            if (_activePanel == _partVisuals || _activePanel == _loadItUpPart)
            {
                MainMenuRef?.OnClickSound();
                ShowOnlyPanel(_secondPart, keepLogo: false);
            }
            else if (_activePanel == _inventorySkins)
            {
                MainMenuRef?.OnClickSound();
                ShowOnlyPanel(_shopItemSkins, keepLogo: false);
            }
            else if (_activePanel == _shopItemSkins)
            {
                MainMenuRef?.OnClickSound();
                PlayCameraAnimation("CamMovement");
                ShowOnlyPanel(_shopPanel, keepLogo: false);
                RefreshShopUI();
            }
            else if (_activePanel == _secondPart || _activePanel == _shopPanel || _activePanel == _proMenu || _activePanel == _gameJoltModal)
            {
                MainMenuRef?.OnClickSound();
                ShowOnlyPanel(_firstPart, keepLogo: true);
            }
        }

        private static void AttachHoverTooltip(VisualElement elem, Label tooltipLabel, string text)
        {
            if (elem == null || tooltipLabel == null) return;
            elem.RegisterCallback<MouseEnterEvent>(_ =>
            {
                tooltipLabel.text = text;
                tooltipLabel.RemoveFromClassList("hidden");
            });
            elem.RegisterCallback<MouseLeaveEvent>(_ =>
            {
                tooltipLabel.AddToClassList("hidden");
            });
        }

        public void RefreshAllFromPrefs()
        {
            if (!_uiBound) return;

            SetToggleSilent(_optSlendrina, GameSettingsKeys.GetBool(GameSettingsKeys.SlendrinaEnabled, true));
            SetToggleSilent(_optGranny, GameSettingsKeys.GetBool(GameSettingsKeys.GrannyEnabled, true));
            SetToggleSilent(_optGrandpa, GameSettingsKeys.GetBool(GameSettingsKeys.GrandpaEnabled, true));
            SetToggleSilent(_optMusic, GameSettingsKeys.GetBool(GameSettingsKeys.MusicEnabled, true));
            SetToggleSilent(_optSmooth, GameSettingsKeys.GetBool(GameSettingsKeys.SmoothMovement, true));

            bool unlockedNM = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockNightmare, false);
            bool unlockedGrannyWP = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockGrannyWP, false);
            bool unlockedSeed = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockSeedSystem, false);
            bool unlockedExtras = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockExtras, false);
            bool unlockedVer = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockVersionControl, false);
            bool unlockedImp = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockImpossible, false);

            SetVisible(_optNM, unlockedNM);
            SetVisible(_wrapGrannyWP ?? (VisualElement)_optGrannyWP, unlockedGrannyWP);
            SetVisible(_wrapSeed ?? (VisualElement)_optSeed, unlockedSeed);
            SetVisible(_wrapExtras ?? (VisualElement)_optExtras, unlockedExtras);
            SetVisible(_versionContainer, unlockedVer);

            bool anyUnlocked = unlockedNM || unlockedGrannyWP || unlockedSeed || unlockedExtras || unlockedVer || unlockedImp;
            SetVisible(_nothingUnlockedText, !anyUnlocked);

            SetToggleSilent(_optNM, unlockedNM && GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false));
            SetToggleSilent(_optGrannyWP, unlockedGrannyWP && GameSettingsKeys.GetBool(GameSettingsKeys.GrannyWeapon, false));
            SetToggleSilent(_optSeed, unlockedSeed && GameSettingsKeys.GetBool(GameSettingsKeys.SeedSystemEnabled, false));
            SetToggleSilent(_optExtras, unlockedExtras && GameSettingsKeys.GetBool(GameSettingsKeys.ExtrasEnabled, false));
            SetToggleSilent(_optRandomSeed, GameSettingsKeys.GetBool(GameSettingsKeys.RandomSeed, true));

            if (_diffSlider != null)
            {
                _diffSlider.highValue = unlockedImp ? 4f : 3f;
                int diff = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Difficulty, 1), 0, unlockedImp ? 4 : 3);
                _diffSlider.SetValueWithoutNotify(diff);
                UpdateDifficultyDisplay(diff);
            }

            if (_volumeSlider != null)
                _volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(GameSettingsKeys.Volume, 0.8f));

            if (_versionSlider != null)
            {
                int ver = unlockedVer ? Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.GameVersion, 2), 0, 2) : 2;
                _versionSlider.SetValueWithoutNotify(ver);
                UpdateVersionDisplay(ver);
            }

            if (_presetSlider != null)
            {
                int preset = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Preset, 0), 0, 7);
                _presetSlider.SetValueWithoutNotify(preset);
                UpdatePresetDisplay(preset);
            }

            if (_seedInput != null)
                _seedInput.SetValueWithoutNotify(PlayerPrefs.GetInt(GameSettingsKeys.GameSeed, 0).ToString());

            RefreshSeedAndPresetVisibility();
            RefreshSeedInputState();

            // Visuals
            int outline = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Outlines, 0), 0, 10);
            _outlineSlider?.SetValueWithoutNotify(outline);
            UpdateOutlineDisplay(outline);

            int fovIdx = Mathf.Clamp(Mathf.RoundToInt(PlayerPrefs.GetFloat(GameSettingsKeys.FOV, 1f)), 0, 7);
            _fovSlider?.SetValueWithoutNotify(fovIdx);
            UpdateFovDisplay(fovIdx);

            int qual = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Quality, 2), 0, 3);
            _qualitySlider?.SetValueWithoutNotify(qual);
            UpdateQualityDisplay(qual);

            SetToggleSilent(_optFog, GameSettingsKeys.GetBool(GameSettingsKeys.FogEnabled, true));
            SetToggleSilent(_optVsync, GameSettingsKeys.GetBool(GameSettingsKeys.VSync, true));
            SetToggleSilent(_optLimping, GameSettingsKeys.GetBool(GameSettingsKeys.LimpingEnabled, true));
            SetToggleSilent(_optRealtimeLights, GameSettingsKeys.GetBool(GameSettingsKeys.RealtimeLights, true));
            SetToggleSilent(_optImageEffects, GameSettingsKeys.GetBool("ImageEffects", true));
            SetToggleSilent(_optColorGrading, GameSettingsKeys.GetBool(GameSettingsKeys.EffectColorGrading, true));
            SetToggleSilent(_optMotionBlur, GameSettingsKeys.GetBool(GameSettingsKeys.EffectMotionBlur, false));
            SetToggleSilent(_optDOF, GameSettingsKeys.GetBool(GameSettingsKeys.EffectDepthOfField, false));
            SetToggleSilent(_optChaseEffect, GameSettingsKeys.GetBool(GameSettingsKeys.EffectChase, true));
            SetToggleSilent(_optAO, GameSettingsKeys.GetBool(GameSettingsKeys.EffectAmbientOcclusion, true));
            SetToggleSilent(_optBloom, GameSettingsKeys.GetBool(GameSettingsKeys.EffectBloom, false));
            SetToggleSilent(_optOcclu, GameSettingsKeys.GetBool(GameSettingsKeys.OcclusionCulling, true));

            if (_gjNameLabel != null)
                _gjNameLabel.text = PlayerPrefs.GetString("GJ_Username", "Guest");

            RefreshShopUI();
            RefreshInventorySkinsUI();
        }

        private void RefreshSeedAndPresetVisibility()
        {
            bool useSeed = _optSeed != null && _optSeed.value && GameSettingsKeys.GetBool(GameSettingsKeys.UnlockSeedSystem, false);
            SetVisible(_seedStuff, useSeed);
            SetVisible(_presetContainer, !useSeed);
        }

        private void RefreshSeedInputState()
        {
            if (_seedInput == null || _optRandomSeed == null) return;
            _seedInput.SetEnabled(!_optRandomSeed.value);
        }

        private void UpdateDifficultyDisplay(int diff)
        {
            string[] names = { "Easy", "Normal", "Hard", "Extreme", "Impossible" };
            string[] descs =
            {
                "* No creaking floors\n* Enemies move slow\n* The dumbwaiter has electricity",
                "* Enemies move at normal speed",
                "* Enemies move a bit faster",
                "* Enemies move faster than you",
                "* Enemies move way faster than you\n* There are more floor creaks\n* The atmosphere is dark"
            };
            int idx = Mathf.Clamp(diff, 0, names.Length - 1);
            if (_diffText != null) _diffText.text = "Difficulty - " + names[idx];
            if (_diffBoxTitle != null) _diffBoxTitle.text = "Difficulty: " + names[idx];
            if (_diffBoxDesc != null) _diffBoxDesc.text = descs[idx];
        }

        private void UpdateVersionDisplay(int ver)
        {
            string[] labels = { "Game Version (1.0)", "Game Version (1.1)", "Game Version (1.2)" };
            if (_verText != null) _verText.text = labels[Mathf.Clamp(ver, 0, 2)];
        }

        private void UpdatePresetDisplay(int preset)
        {
            if (_presetText == null) return;
            if (preset == 0) _presetText.text = "Item Preset Chooser (In order)";
            else if (preset >= 1 && preset <= 6) _presetText.text = $"Item Preset Chooser ({preset})";
            else _presetText.text = "Item Preset Chooser (Random)";
        }

        private void UpdateOutlineDisplay(int val)
        {
            if (_outlineText != null)
                _outlineText.text = val <= 0 ? "Outlines (off)" : $"Outlines ({val})";

            if (_outlinePreview != null && outlineExampleSprites != null && outlineExampleSprites.Length > 0)
            {
                int idx = Mathf.Clamp(val, 0, outlineExampleSprites.Length - 1);
                if (outlineExampleSprites[idx] != null)
                    _outlinePreview.style.backgroundImage = new StyleBackground(outlineExampleSprites[idx]);
            }
        }

        private void UpdateFovDisplay(int fovIdx)
        {
            float deg = 60f + fovIdx * 5f;
            if (_fovText != null) _fovText.text = $"Field of view ({deg:0})";
        }

        private void UpdateQualityDisplay(int qual)
        {
            string[] qNames = { "very low", "low", "medium", "high" };
            if (_qualityText != null) _qualityText.text = $"Texture quality ({qNames[Mathf.Clamp(qual, 0, 3)]})";
        }

        public void ShowOptionsPanel() => ShowOnlyPanel(_secondPart, keepLogo: false);
        public void ShowMainPanel() => ShowOnlyPanel(_firstPart, keepLogo: true);
        public void ShowLoadingPanel() => ShowOnlyPanel(_thirdPart, keepLogo: false);

        public void SetLoadingText(string txt)
        {
            if (_loadingText != null) _loadingText.text = txt;
        }

        public void SetBlackFadeAlpha(float alpha)
        {
            if (_blackFade == null) return;
            _blackFade.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, Mathf.Clamp01(alpha)));
            _blackFade.style.display = alpha <= 0.005f ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void OpenShop()
        {
            MainMenuRef?.OnClickSound();
            ShowOnlyPanel(_shopPanel, keepLogo: false);
            SetShopPage(1);
            RefreshShopUI();
        }

        private void SetShopPage(int page)
        {
            _shopPage = Mathf.Clamp(page, 1, 2);
            SetVisible(_shopList1, _shopPage == 1);
            SetVisible(_shopList2, _shopPage == 2);
            SetVisible(_shopArrowBack, _shopPage > 1);
            SetVisible(_shopArrowNext, _shopPage < 2);
            if (_shopCounterText != null) _shopCounterText.text = $"{_shopPage} / 2";
        }

        public void RefreshShopUI()
        {
            int coins = PlayerPrefs.GetInt(GameSettingsKeys.Coins, 0);
            if (_coinCountText != null) _coinCountText.text = coins.ToString();
            if (_capsuleCoinCountText != null) _capsuleCoinCountText.text = coins.ToString();

            SetVisible(_coverGrannyWP, GameSettingsKeys.GetBool(GameSettingsKeys.UnlockGrannyWP, false));
            SetVisible(_coverExtras, GameSettingsKeys.GetBool(GameSettingsKeys.UnlockExtras, false));
            SetVisible(_coverSeed, GameSettingsKeys.GetBool(GameSettingsKeys.UnlockSeedSystem, false));
            SetVisible(_coverNM, GameSettingsKeys.GetBool(GameSettingsKeys.UnlockNightmare, false));
            SetVisible(_coverIMP, GameSettingsKeys.GetBool(GameSettingsKeys.UnlockImpossible, false));
            SetVisible(_coverVer, GameSettingsKeys.GetBool(GameSettingsKeys.UnlockVersionControl, false));
        }

        private void PlayCameraAnimation(string clipName)
        {
            if (MainMenuRef == null || MainMenuRef.Cam == null) return;
            var anim = MainMenuRef.Cam.GetComponent<SpecificAnimInitiate>();
            anim?.PlayAnimation(clipName);
        }

        private void BuyProduct(string unlockKey, int price)
        {
            if (GameSettingsKeys.GetBool(unlockKey, false)) return;
            int coins = PlayerPrefs.GetInt(GameSettingsKeys.Coins, 0);
            if (coins < price)
            {
                MainMenuRef?.OnClickSound();
                ShowNotEnoughCoinsWarning();
                return;
            }
            PlayerPrefs.SetInt(GameSettingsKeys.Coins, coins - price);
            GameSettingsKeys.SetBool(unlockKey, true);
            PlayerPrefs.Save();
            if (MainMenuRef != null && MainMenuRef.BuySound != null)
                MainMenuRef.BuySound.Play();
            RefreshAllFromPrefs();
        }

        public void ShowNotEnoughCoinsWarning()
        {
            if (_activePanel == _shopItemSkins)
                _capsuleNotEnoughCoinsText?.RemoveFromClassList("hidden");
            else
                _notEnoughCoinsText?.RemoveFromClassList("hidden");
            CancelInvoke(nameof(HideNotEnoughCoinsWarning));
            Invoke(nameof(HideNotEnoughCoinsWarning), 1.8f);
        }

        private void HideNotEnoughCoinsWarning()
        {
            _notEnoughCoinsText?.AddToClassList("hidden");
            _capsuleNotEnoughCoinsText?.AddToClassList("hidden");
        }

        public void ShowCapsuleReward(string text)
        {
            if (_gotNewItemText == null) return;
            _gotNewItemText.text = text;
            _gotNewItemText.RemoveFromClassList("hidden");
        }

        public void RefreshInventorySkinsUI()
        {
            int magFrags = PlayerPrefs.GetInt(GameSettingsKeys.SkinMagentaFragments, 0);
            int iceFrags = PlayerPrefs.GetInt(GameSettingsKeys.SkinIceFragments, 0);
            int lavaFrags = PlayerPrefs.GetInt(GameSettingsKeys.SkinLavaFragments, 0);
            bool magOn = GameSettingsKeys.GetBool(GameSettingsKeys.SkinMagentaOn, false) || magFrags >= 6;
            bool iceOn = GameSettingsKeys.GetBool(GameSettingsKeys.SkinIceOn, false) || iceFrags >= 6;
            bool lavaOn = GameSettingsKeys.GetBool(GameSettingsKeys.SkinLavaOn, false) || lavaFrags >= 6;

            if (_indMagenta != null) _indMagenta.text = $"{Mathf.Min(magFrags, 6)}/6";
            if (_indIcy != null) _indIcy.text = $"{Mathf.Min(iceFrags, 6)}/6";
            if (_indLava != null) _indLava.text = $"{Mathf.Min(lavaFrags, 6)}/6";

            string active = PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default");
            _togMagenta?.SetEnabled(magOn);
            _togIce?.SetEnabled(iceOn);
            _togLava?.SetEnabled(lavaOn);

            SetToggleSilent(_togMagenta, active == "Magenta" && magOn);
            SetToggleSilent(_togIce, active == "Ice" && iceOn);
            SetToggleSilent(_togLava, active == "Lava" && lavaOn);
            SetToggleSilent(_togDefault, active == "Default" || (!magOn && !iceOn && !lavaOn));
        }

        private void BindSkinToggle(Toggle tog, string skinName)
        {
            if (tog == null) return;
            tog.RegisterValueChangedCallback(evt =>
            {
                if (!evt.newValue)
                {
                    if (PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default") == skinName)
                        tog.SetValueWithoutNotify(true);
                    return;
                }
                PlayerPrefs.SetString(GameSettingsKeys.ActiveSkin, skinName);
                PlayerPrefs.Save();
                MainMenuRef?.OnClickSound();
                CapsuleRef?.ApplySlingshotSkin(skinName);
                RefreshInventorySkinsUI();
            });
        }

        private void OpenAchievements()
        {
            MainMenuRef?.OnClickSound();
            ShowOnlyPanel(_proMenu, keepLogo: false);
            SetAchievementPage(1);
        }

        private void SetAchievementPage(int page)
        {
            _achPage = Mathf.Clamp(page, 1, 2);
            SetVisible(_proArrowBack, _achPage > 1);
            SetVisible(_proArrowNext, _achPage < 2);
            SetVisible(_routeAchNotice, _achPage == 1);
            if (_proCounterText != null) _proCounterText.text = $"{_achPage} / 2";

            if (_achievementsContainer == null) return;
            _achievementsContainer.Clear();

            int start = (_achPage - 1) * 11;
            int end = Mathf.Min(start + 11, AllAchievements.Length);
            for (int i = start; i < end; i++)
            {
                var entry = AllAchievements[i];
                bool unlocked = GameSettingsKeys.GetBool(entry.PrefKey, false);

                var card = new VisualElement();
                card.AddToClassList("ach-card");

                var icon = new VisualElement();
                icon.AddToClassList("ach-icon");
                if (unlocked) icon.AddToClassList("ach-icon-unlocked");
                Sprite spr = FindAchievementSprite(entry.SpriteName);
                if (spr != null) icon.style.backgroundImage = new StyleBackground(spr);

                var textCol = new VisualElement();
                textCol.style.flexShrink = 1;
                textCol.style.justifyContent = Justify.Center;

                var titleLbl = new Label(entry.Title);
                titleLbl.AddToClassList("osp-label");
                titleLbl.style.fontSize = 26;
                titleLbl.style.unityTextAlign = TextAnchor.UpperLeft;
                titleLbl.style.marginBottom = 4;

                var descLbl = new Label(entry.Description);
                descLbl.AddToClassList("osp-label");
                descLbl.style.fontSize = 21;
                descLbl.style.color = Color.white;
                descLbl.style.unityTextAlign = TextAnchor.UpperLeft;
                descLbl.style.whiteSpace = WhiteSpace.Normal;

                textCol.Add(titleLbl);
                textCol.Add(descLbl);
                card.Add(icon);
                card.Add(textCol);
                _achievementsContainer.Add(card);
            }
        }

        private Sprite FindAchievementSprite(string spriteName)
        {
            if (achievementSprites == null) return null;
            for (int i = 0; i < achievementSprites.Length; i++)
            {
                if (achievementSprites[i] != null && achievementSprites[i].name == spriteName)
                    return achievementSprites[i];
            }
            return null;
        }

        private void OpenGameJoltModal()
        {
            MainMenuRef?.OnClickSound();
            if (_gjUserField != null)
                _gjUserField.SetValueWithoutNotify(PlayerPrefs.GetString("GJ_Username", ""));
            if (_gjTokenField != null)
                _gjTokenField.SetValueWithoutNotify(PlayerPrefs.GetString("GJ_Token", ""));
            _gjErrorText?.AddToClassList("hidden");
            ShowOnlyPanel(_gameJoltModal, keepLogo: false);
        }

        private void HandleGameJoltSignIn()
        {
            string user = _gjUserField != null ? _gjUserField.value.Trim() : "";
            string token = _gjTokenField != null ? _gjTokenField.value.Trim() : "";
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(token))
            {
                if (_gjErrorText != null)
                {
                    _gjErrorText.text = "Please enter both Username and Token.";
                    _gjErrorText.RemoveFromClassList("hidden");
                }
                return;
            }
            _gjErrorText?.AddToClassList("hidden");
            if (_gjRememberToggle != null && _gjRememberToggle.value)
            {
                PlayerPrefs.SetString("GJ_Username", user);
                PlayerPrefs.SetString("GJ_Token", token);
                PlayerPrefs.Save();
            }
            if (_gjNameLabel != null) _gjNameLabel.text = user;
            GameJoltRef?.SignInStart();
            ShowOnlyPanel(_firstPart, keepLogo: true);
        }

        private void ShowOnlyPanel(VisualElement target, bool keepLogo)
        {
            _activePanel = target;
            VisualElement[] all = { _firstPart, _secondPart, _partVisuals, _loadItUpPart, _thirdPart, _shopPanel, _shopItemSkins, _inventorySkins, _proMenu, _gameJoltModal };
            foreach (var p in all)
                SetVisible(p, p == target);
            SetVisible(_logoContainer, keepLogo);
            _optionsTooltip?.AddToClassList("hidden");
            _visualsTooltip?.AddToClassList("hidden");
        }

        private static void SetVisible(VisualElement el, bool visible)
        {
            if (el == null) return;
            if (visible) el.RemoveFromClassList("hidden");
            else el.AddToClassList("hidden");
        }

        private static void SetToggleSilent(Toggle t, bool value)
        {
            if (t != null) t.SetValueWithoutNotify(value);
        }
    }
}
