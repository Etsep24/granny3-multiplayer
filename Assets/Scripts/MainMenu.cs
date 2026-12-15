using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Granny3OSP.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Audio & Objects")]
    public GameObject MusicG;
    public AudioSource Sounds;
    public AudioClip SwitchToggle;
    public GameObject CamHallway;
    public GameObject FirstP;
    public GameObject SecondP;
    public GameObject TipMenu;
    public bool SettingsSet;
    public GameObject[] OptionsFirstHalf;
    public Animation LogoAnim;

    [Header("URP Post Processing")]
    public VolumeProfile Profile;

    [Header("Character Previews")]
    public GameObject GrannyP;
    public GameObject GrandpaP;
    public GameObject Bat;
    public GameObject Slingshot;
    public GameObject SlendrinaMenu;
    public Transform GrannySP;
    public Transform GrandpaSP;
    public Transform SlendrinaSP;

    [Header("Atmosphere & Materials")]
    public Material NormalSky;
    public Material NMSky;
    public AudioSource BuySound;
    public GameObject TextNotEnough;
    public GameObject Cam;
    public string PlayerPrefsTest = "Volume";
    public GameInputManager GINPUT;
    public Sprite[] OutlineExampleCount;
    public GameObject[] AllOptions;
    public GameObject TextDidntUnlockAnything;
    public bool AbleToTest;
    public GameObject MenuMusic;
    public GameObject MenuMusicNM;
    public AudioSource bgAudio;
    public AudioClip bgNM;
    public AudioClip bgNormal;
    public GameObject SliderPreset;
    public GameObject SeedButton;
    public GameObject fogGround;
    public Renderer[] r;
    public Material fogNM;
    public Material fogNormal;
    public GameObject moonLight;
    public Material slingShot;
    public Texture2D slingNormal;
    public Texture2D slingNM;
    public Texture2D slingIce;
    public Texture2D slingLava;
    public Texture2D slingMagenta;
    public GameJoltMenu gamejoltMenuScript;
    public GameObject textNoticeVERControl;

    private float _fadeAlpha = 1f;
    private bool _fadingIn = true;
    private bool _isLoadingScene;
    private bool _slendrinaPlaced;
    private Light _slendrinaPointLight;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (!PlayerPrefs.HasKey(GameSettingsKeys.Volume))
            PlayerPrefs.SetFloat(GameSettingsKeys.Volume, 0.8f);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.Difficulty))
            PlayerPrefs.SetInt(GameSettingsKeys.Difficulty, 1);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.GrannyEnabled))
            GameSettingsKeys.SetBool(GameSettingsKeys.GrannyEnabled, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.GrandpaEnabled))
            GameSettingsKeys.SetBool(GameSettingsKeys.GrandpaEnabled, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.SlendrinaEnabled))
            GameSettingsKeys.SetBool(GameSettingsKeys.SlendrinaEnabled, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.MusicEnabled))
            GameSettingsKeys.SetBool(GameSettingsKeys.MusicEnabled, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.SmoothMovement))
            GameSettingsKeys.SetBool(GameSettingsKeys.SmoothMovement, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.FOV))
            PlayerPrefs.SetFloat(GameSettingsKeys.FOV, 1f);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.Quality))
            PlayerPrefs.SetInt(GameSettingsKeys.Quality, 2);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.VSync))
            GameSettingsKeys.SetBool(GameSettingsKeys.VSync, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.FogEnabled))
            GameSettingsKeys.SetBool(GameSettingsKeys.FogEnabled, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.EffectColorGrading))
            GameSettingsKeys.SetBool(GameSettingsKeys.EffectColorGrading, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.EffectAmbientOcclusion))
            GameSettingsKeys.SetBool(GameSettingsKeys.EffectAmbientOcclusion, true);
        if (!PlayerPrefs.HasKey(GameSettingsKeys.EffectChase))
            GameSettingsKeys.SetBool(GameSettingsKeys.EffectChase, true);

        if (MenuUIController.Instance != null)
        {
            MenuUIController.Instance.MainMenuRef = this;
            if (MenuUIController.Instance.outlineExampleSprites == null || MenuUIController.Instance.outlineExampleSprites.Length == 0)
                MenuUIController.Instance.outlineExampleSprites = OutlineExampleCount;
            MenuUIController.Instance.BindUI();
            MenuUIController.Instance.RefreshAllFromPrefs();
        }

        ApplyAudioSettings();
        ApplyVisualSettings();
        ApplyPostProcessingSettings();
        ApplyNightmareVisuals();
        SyncPreviewCharacters();
    }

    private void Update()
    {
        if (MenuUIController.Instance == null) return;

        if (_fadingIn && !_isLoadingScene)
        {
            _fadeAlpha = Mathf.MoveTowards(_fadeAlpha, 0f, Time.deltaTime * 1.6f);
            MenuUIController.Instance.SetBlackFadeAlpha(_fadeAlpha);
            if (_fadeAlpha <= 0f) _fadingIn = false;
        }

        if (!_isLoadingScene && Input.GetKeyDown(KeyCode.Escape))
            MenuUIController.Instance.HandleEscapeBack();
    }

    public void ApplyAudioSettings()
    {
        float vol = PlayerPrefs.GetFloat(GameSettingsKeys.Volume, 0.8f);
        AudioListener.volume = vol;

        bool musicOn = GameSettingsKeys.GetBool(GameSettingsKeys.MusicEnabled, true);
        bool nightmare = GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false) &&
                         GameSettingsKeys.GetBool(GameSettingsKeys.UnlockNightmare, false);

        if (bgAudio != null)
        {
            AudioClip target = nightmare ? bgNM : bgNormal;
            if (target != null && bgAudio.clip != target)
            {
                bgAudio.clip = target;
                if (musicOn) bgAudio.Play();
            }
            bgAudio.mute = !musicOn;
        }
        if (MenuMusic != null) MenuMusic.SetActive(musicOn && !nightmare);
        if (MenuMusicNM != null) MenuMusicNM.SetActive(musicOn && nightmare);
    }

    public void ApplyVisualSettings()
    {
        bool vsync = GameSettingsKeys.GetBool(GameSettingsKeys.VSync, true);
        QualitySettings.vSyncCount = vsync ? 1 : 0;

        int qual = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Quality, 2), 0, 3);
        int maxLevel = Mathf.Max(0, QualitySettings.names.Length - 1);
        int targetLevel = Mathf.Clamp(qual, 0, maxLevel);
        QualitySettings.SetQualityLevel(targetLevel, true);
        // Texture mipmap limit: 3=very low, 2=low, 1=medium, 0=high
        QualitySettings.globalTextureMipmapLimit = Mathf.Clamp(3 - qual, 0, 3);

        bool fogOn = GameSettingsKeys.GetBool(GameSettingsKeys.FogEnabled, true);
        if (fogGround != null) fogGround.SetActive(fogOn);

        bool rtLights = GameSettingsKeys.GetBool(GameSettingsKeys.RealtimeLights, true);
        if (moonLight != null) moonLight.SetActive(rtLights);

        bool occlu = GameSettingsKeys.GetBool(GameSettingsKeys.OcclusionCulling, true);
        if (Camera.main != null) Camera.main.useOcclusionCulling = occlu;
    }

    public void ApplyPostProcessingSettings()
    {
        Volume vol = FindFirstObjectByType<Volume>();
        VolumeProfile activeProfile = Profile != null ? Profile : (vol != null ? vol.sharedProfile : null);
        if (activeProfile == null) return;

        bool masterEffects = GameSettingsKeys.GetBool("ImageEffects", true);
        bool cg = masterEffects && GameSettingsKeys.GetBool(GameSettingsKeys.EffectColorGrading, true);
        bool mb = masterEffects && GameSettingsKeys.GetBool(GameSettingsKeys.EffectMotionBlur, false);
        bool dof = masterEffects && GameSettingsKeys.GetBool(GameSettingsKeys.EffectDepthOfField, false);
        bool bloom = masterEffects && GameSettingsKeys.GetBool(GameSettingsKeys.EffectBloom, false);
        bool chase = masterEffects && GameSettingsKeys.GetBool(GameSettingsKeys.EffectChase, true);

        if (activeProfile.TryGet<ColorAdjustments>(out var ca)) ca.active = cg;
        if (activeProfile.TryGet<Tonemapping>(out var tm)) tm.active = cg;
        if (activeProfile.TryGet<MotionBlur>(out var mblur)) mblur.active = mb;
        if (activeProfile.TryGet<DepthOfField>(out var depth)) depth.active = dof;
        if (activeProfile.TryGet<Bloom>(out var bl)) bl.active = bloom;
        if (activeProfile.TryGet<ChromaticAberration>(out var chr)) chr.active = chase;
    }

    public void ApplyNightmareVisuals()
    {
        bool nightmare = GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false) &&
                         GameSettingsKeys.GetBool(GameSettingsKeys.UnlockNightmare, false);

        Material sky = nightmare ? NMSky : NormalSky;
        if (sky != null) RenderSettings.skybox = sky;

        if (r != null)
        {
            Material fm = nightmare ? fogNM : fogNormal;
            if (fm != null)
            {
                foreach (var rend in r)
                {
                    if (rend != null) rend.sharedMaterial = fm;
                }
            }
        }

        if (slingShot != null)
        {
            string activeSkin = PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default");
            Texture2D tex = activeSkin switch
            {
                "Lava" => slingLava,
                "Ice" => slingIce,
                "Magenta" => slingMagenta,
                _ => nightmare ? slingNM : slingNormal
            };
            if (tex != null) slingShot.mainTexture = tex;
        }

        ApplyAudioSettings();
    }

    public void SyncPreviewCharacters()
    {
        bool grannyOn = GameSettingsKeys.GetBool(GameSettingsKeys.GrannyEnabled, true);
        bool grandpaOn = GameSettingsKeys.GetBool(GameSettingsKeys.GrandpaEnabled, true);
        bool slendrinaOn = GameSettingsKeys.GetBool(GameSettingsKeys.SlendrinaEnabled, true);
        bool grannySling = GameSettingsKeys.GetBool(GameSettingsKeys.GrannyWeapon, false) &&
                           GameSettingsKeys.GetBool(GameSettingsKeys.UnlockGrannyWP, false);

        if (GrannyP != null)
        {
            if (grannyOn && GrannySP != null)
                GrannyP.transform.SetPositionAndRotation(GrannySP.position, GrannySP.rotation);
            GrannyP.SetActive(grannyOn);
        }

        if (GrandpaP != null)
        {
            if (grandpaOn && GrandpaSP != null)
                GrandpaP.transform.SetPositionAndRotation(GrandpaSP.position, GrandpaSP.rotation);
            GrandpaP.SetActive(grandpaOn);
        }

        if (SlendrinaMenu != null)
        {
            if (slendrinaOn && SlendrinaSP != null && !_slendrinaPlaced)
            {
                SlendrinaMenu.transform.SetPositionAndRotation(SlendrinaSP.position, SlendrinaSP.rotation);
                _slendrinaPlaced = true;
            }
            SlendrinaMenu.SetActive(slendrinaOn);
            if (slendrinaOn)
                EnsureSlendrinaLight();
        }

        if (Bat != null) Bat.SetActive(grannyOn && !grannySling);
        if (Slingshot != null)
        {
            if (GrannyP != null && Slingshot.layer != GrannyP.layer)
                SetLayerRecursive(Slingshot.transform, GrannyP.layer);
            Slingshot.SetActive(grannyOn && grannySling);
        }
    }

    private void EnsureSlendrinaLight()
    {
        if (SlendrinaMenu == null) return;
        if (_slendrinaPointLight == null)
            _slendrinaPointLight = SlendrinaMenu.GetComponentInChildren<Light>(true);

        if (_slendrinaPointLight == null)
        {
            var lightGo = new GameObject("SlendrinaLightMenu");
            lightGo.transform.SetParent(SlendrinaMenu.transform, false);
            // Offset toward the viewer (+Z local / waist-to-head Y) matching Granny/Grandpa LightMenu
            lightGo.transform.localPosition = new Vector3(0f, 0.35f, 1.8f);
            _slendrinaPointLight = lightGo.AddComponent<Light>();
        }

        _slendrinaPointLight.type = LightType.Point;
        _slendrinaPointLight.color = new Color(0.62f, 0.70f, 1f, 1f);
        _slendrinaPointLight.intensity = 3.6f;
        _slendrinaPointLight.range = 6.5f;
        _slendrinaPointLight.shadows = LightShadows.None;
        _slendrinaPointLight.cullingMask = ~0;
        _slendrinaPointLight.enabled = true;
    }

    private static void SetLayerRecursive(Transform t, int layer)
    {
        t.gameObject.layer = layer;
        for (int i = 0; i < t.childCount; i++)
            SetLayerRecursive(t.GetChild(i), layer);
    }

    public void OnClickSound()
    {
        if (Sounds != null && SwitchToggle != null)
            Sounds.PlayOneShot(SwitchToggle);
        else if (Sounds != null)
            Sounds.Play();
    }

    public void OnClickPlay()
    {
        StartCoroutine(TimerLeanInToOptions());
    }

    private IEnumerator TimerLeanInToOptions()
    {
        if (CamHallway != null)
        {
            var anim = CamHallway.GetComponent<Animation>();
            if (anim != null && anim.GetClip("CamOptions") != null)
                anim.Play("CamOptions");
            else if (anim != null && anim.clip != null)
                anim.Play();
        }
        yield return new WaitForSeconds(0.45f);
        MenuUIController.Instance?.ShowOptionsPanel();
    }

    public void BackToMain()
    {
        MenuUIController.Instance?.ShowMainPanel();
    }

    public void PlayLoad()
    {
        DifficultyLevel.MarkStartedFromMenu();
        PlayerPrefs.Save();
        if (_isLoadingScene) return;
        _isLoadingScene = true;
        StartCoroutine(Timerloading());
    }

    private IEnumerator Timerloading()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 2.2f;
            MenuUIController.Instance?.SetBlackFadeAlpha(t);
            yield return null;
        }

        MenuUIController.Instance?.SetBlackFadeAlpha(0f);
        MenuUIController.Instance?.ShowLoadingPanel();

        AsyncOperation op = SceneManager.LoadSceneAsync("Scene");
        if (op != null)
        {
            op.allowSceneActivation = false;
            yield return new WaitForSeconds(1.2f);
            while (op.progress < 0.9f)
                yield return null;
            op.allowSceneActivation = true;
        }
        else
        {
            SceneManager.LoadScene("Scene");
        }
    }

    public void OnApplicationQuit()
    {
        PlayerPrefs.Save();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void LoadGame()
    {
        PlayLoad();
    }
}
