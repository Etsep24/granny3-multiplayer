using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class Days : MonoBehaviour
{
    public GameObject ShakeCam;
    public GameObject GroundC;
    public GameObject Player;
    public GameObject CamN;
    public Animation CamAnimRise;
    public Transform PositionPlayerBack;
    public bool WakingUp = true;
    public float CurrentDay;
    public bool ExtraDay;
    public float FadeSpeedText = 2.5f;
    public AudioSource DayTextPopup;
    public GameObject UIElements;
    public bool BeganDay;
    public GameObject Day4Blood;
    public GameObject BedBlood;
    public GameObject PauseManager;
    public Renderer[] ShadowsOnObjs;
    public GameObject elevatorVariableEasy;
    public GameObject NormalFeature;
    public GameObject HardPlusFeature;
    public GameObject ImpossibleFeature;
    public GameObject ammoOffExtreme;
    public GameObject ammoOffImpossible;
    public BoxCollider offFlameColliderImpossible;
    public GameObject[] electricSwitches;
    public GameObject padlockLockBalloon;
    public GameObject Texts;
    public BGManager BGManager;
    public ScreenEffects ScreenEffects;
    public PickRay RayPick;
    public AudioSource IGSource;
    public AudioSource OutSource;
    public AudioSource HuntSource;
    public AudioSource enemySee;
    public Material Normal;
    public Material NM;
    public AudioClip HuntDefaultNM;
    public AudioClip bgOutsideNM;
    public AudioClip BGNM;
    public AudioClip enemySeeNM;
    public EnemyController EC;
    public Furniture Furni;
    public RayRemoveTraps RemoveRay;
    public float ValueFade;
    public GameObject[] BCams;
    public Gameovers GOvers;
    public GameObject NMStuff;
    public GameObject NMStuff2;
    public Material crow;
    public Material water;
    public Texture waterNM;
    public Texture crowNM;
    public Texture waterNo;
    public Texture crowNo;
    public Material[] buttons;
    public Color normalColor = Color.white;
    public Color NMColor = Color.red;
    public Material guillotineNM;
    public Renderer guillotineMesh;
    public Material hotAirBalloonMat;
    public Texture2D normalHotAir;
    public Texture2D NMHotAir;
    public Material underwaterSub;
    public Texture2D normalSub;
    public Texture2D NMSub;
    public ParticleSystem underwaterEffects;
    public Color bloodyWaterColor = new Color(0.55f, 0.05f, 0.05f, 1f);
    public Renderer waterSubmarineEntrance;
    public Material newNMMaterialWater;
    public Renderer alligatorWater;
    public Texture2D alligatorNM;
    public Color alligatorRedColor = new Color(0.5f, 0.05f, 0.05f, 1f);
    public Light[] LightsAffected;
    public DoorLogic[] lockPickedDoorsImpossible;
    public GameObject[] AmmoDisableImpossible;
    public ClosetUnhid CUnh1;
    public ClosetUnhid CUnh2;
    public GameObject[] DeactivatedOnStart;
    public RayRemoveTraps RRay;
    public Material slingShot;
    public Texture2D slingNormal;
    public Texture2D slingNM;
    public Texture2D slingIce;
    public Texture2D slingLava;
    public Texture2D slingMagenta;
    public AI_Granny AIGranny;
    public AI_Grandpa AIGrandpa;
    public GameObject LavaPrison_Granny;
    public GameObject IcePrison_Granny;
    public GameObject PowerPrison_Granny;
    public GameObject LavaPrison_Grandpa;
    public GameObject IcePrison_Grandpa;
    public GameObject PowerPrison_Grandpa;
    public GameObject groundFog;
    public Renderer[] fogs;
    public Material NMFog;

    [Header("Openables")]
    public Animated[] AnimatedOnes;
    public DoorLogic[] Doors;

    private Coroutine _dayRoutine;

    private void Start()
    {
        if (DeactivatedOnStart != null)
        {
            foreach (var obj in DeactivatedOnStart)
                if (obj != null) obj.SetActive(false);
        }

        ApplyDifficultyAndModeSettings();
        ApplyNightmareAndSkins();
        GameHUDController.Instance?.RefreshGameInfoStats();
        StartNew();
    }

    private void Update()
    {
        if (WakingUp && !Paused.IsPaused && Input.GetKeyDown(KeyCode.B))
        {
            if (_dayRoutine != null) StopCoroutine(_dayRoutine);
            FinishWakingUpImmediately();
        }
    }

    private void ApplyDifficultyAndModeSettings()
    {
        int diff = DifficultyLevel.Current;

        if (elevatorVariableEasy != null) elevatorVariableEasy.SetActive(diff == 0);
        if (NormalFeature != null) NormalFeature.SetActive(diff >= 1);
        if (HardPlusFeature != null) HardPlusFeature.SetActive(diff >= 2);
        if (ImpossibleFeature != null) ImpossibleFeature.SetActive(diff >= 4);
        if (ammoOffExtreme != null) ammoOffExtreme.SetActive(diff < 3);
        if (ammoOffImpossible != null) ammoOffImpossible.SetActive(diff < 4);
        if (offFlameColliderImpossible != null) offFlameColliderImpossible.enabled = diff < 4;

        if (diff >= 4)
        {
            if (lockPickedDoorsImpossible != null)
            {
                foreach (var d in lockPickedDoorsImpossible)
                    if (d != null) d.Locked = true;
            }
            if (AmmoDisableImpossible != null)
            {
                foreach (var a in AmmoDisableImpossible)
                    if (a != null) a.SetActive(false);
            }
            RenderSettings.ambientIntensity = 0.35f;
        }

        bool fogOn = GameSettingsKeys.GetBool(GameSettingsKeys.FogEnabled, true);
        if (groundFog != null) groundFog.SetActive(fogOn);

        bool vsync = GameSettingsKeys.GetBool(GameSettingsKeys.VSync, true);
        QualitySettings.vSyncCount = vsync ? 1 : 0;
        int qual = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Quality, 2), 0, 3);
        QualitySettings.globalTextureMipmapLimit = Mathf.Clamp(3 - qual, 0, 3);
    }

    private void ApplyNightmareAndSkins()
    {
        bool nm = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockNightmare, false) &&
                  GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false);

        if (NMStuff != null) NMStuff.SetActive(nm);
        if (NMStuff2 != null) NMStuff2.SetActive(nm);

        if (nm)
        {
            if (NM != null) RenderSettings.skybox = NM;
            if (HuntSource != null && HuntDefaultNM != null) HuntSource.clip = HuntDefaultNM;
            if (OutSource != null && bgOutsideNM != null) OutSource.clip = bgOutsideNM;
            if (IGSource != null && BGNM != null) IGSource.clip = BGNM;
            if (enemySee != null && enemySeeNM != null) enemySee.clip = enemySeeNM;

            if (crow != null && crowNM != null) crow.mainTexture = crowNM;
            if (water != null && waterNM != null) water.mainTexture = waterNM;
            if (hotAirBalloonMat != null && NMHotAir != null) hotAirBalloonMat.mainTexture = NMHotAir;
            if (underwaterSub != null && NMSub != null) underwaterSub.mainTexture = NMSub;
            if (guillotineMesh != null && guillotineNM != null) guillotineMesh.sharedMaterial = guillotineNM;
            if (waterSubmarineEntrance != null && newNMMaterialWater != null) waterSubmarineEntrance.sharedMaterial = newNMMaterialWater;
            if (alligatorWater != null)
            {
                if (alligatorNM != null) alligatorWater.material.mainTexture = alligatorNM;
                alligatorWater.material.color = alligatorRedColor;
            }
            if (fogs != null && NMFog != null)
            {
                foreach (var fg in fogs)
                    if (fg != null) fg.sharedMaterial = NMFog;
            }
            if (buttons != null)
            {
                foreach (var bm in buttons)
                    if (bm != null) bm.color = NMColor;
            }
            if (LightsAffected != null)
            {
                foreach (var l in LightsAffected)
                    if (l != null) l.color = new Color(0.95f, 0.25f, 0.25f);
            }
        }
        else
        {
            if (Normal != null) RenderSettings.skybox = Normal;
            if (crow != null && crowNo != null) crow.mainTexture = crowNo;
            if (water != null && waterNo != null) water.mainTexture = waterNo;
            if (hotAirBalloonMat != null && normalHotAir != null) hotAirBalloonMat.mainTexture = normalHotAir;
            if (underwaterSub != null && normalSub != null) underwaterSub.mainTexture = normalSub;
            if (buttons != null)
            {
                foreach (var bm in buttons)
                    if (bm != null) bm.color = normalColor;
            }
        }

        if (slingShot != null)
        {
            string skin = PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default");
            Texture2D t = skin switch
            {
                "Lava" => slingLava,
                "Ice" => slingIce,
                "Magenta" => slingMagenta,
                _ => nm ? slingNM : slingNormal
            };
            if (t != null) slingShot.mainTexture = t;
        }

        GameHUDController.Instance?.ApplyNightmareHUDTheme(nm);
    }

    public void StartNew()
    {
        CurrentDay += 1f;
        if (CurrentDay > 5f)
        {
            if (ExtraDay)
            {
                ExtraDay = false;
                CurrentDay = 5f;
            }
            else
            {
                GOvers?.GameOverCall();
                return;
            }
        }

        if (_dayRoutine != null) StopCoroutine(_dayRoutine);
        _dayRoutine = StartCoroutine(StartDays());
    }

    public IEnumerator StartDays()
    {
        WakingUp = true;
        BeganDay = false;

        GameHUDController.Instance?.SetMainHudVisible(false);
        GameHUDController.Instance?.SetBlackStartAlpha(1f);
        FindFirstObjectByType<PlayerStatus>()?.ClearDeathVisuals();

        PlayerBackInTheProperSpot();
        DoorsClose();
        NoiseObjectsKilled();
        KillRagdolls();
        DisableCaught();
        CamFOVReset();
        Furni?.CleanUp();
        EC?.EnemyRearrange();

        int dayNum = Mathf.Clamp(Mathf.RoundToInt(CurrentDay), 1, 5);
        bool isDay4Plus = dayNum >= 4;
        if (Day4Blood != null) Day4Blood.SetActive(isDay4Plus);
        if (BedBlood != null) BedBlood.SetActive(isDay4Plus);
        GameHUDController.Instance?.SetDay4BloodVisible(isDay4Plus);

        if (DayTextPopup != null) DayTextPopup.Play();

        float a = 0f;
        while (a < 1f)
        {
            a += Time.deltaTime * FadeSpeedText;
            GameHUDController.Instance?.ShowDayBanner(dayNum, a);
            yield return null;
        }

        yield return new WaitForSeconds(1.2f);

        while (a > 0f)
        {
            a -= Time.deltaTime * FadeSpeedText;
            GameHUDController.Instance?.ShowDayBanner(dayNum, a);
            yield return null;
        }
        GameHUDController.Instance?.ShowDayBanner(dayNum, 0f);

        if (CamAnimRise != null)
        {
            string riseClip = "PlayerRise";
            if (CamAnimRise.GetClip(riseClip) == null)
                riseClip = CamAnimRise.GetClip("PlayerRiseNy") != null ? "PlayerRiseNy" : (CamAnimRise.clip != null ? CamAnimRise.clip.name : null);

            if (!string.IsNullOrEmpty(riseClip) && CamAnimRise.GetClip(riseClip) != null)
            {
                CamAnimRise.clip = CamAnimRise.GetClip(riseClip);
                CamAnimRise.Rewind(riseClip);
                CamAnimRise[riseClip].speed = 1f;
                CamAnimRise.Play(riseClip);
            }
        }

        float black = 1f;
        while (black > 0f)
        {
            black -= Time.deltaTime * 1.15f;
            GameHUDController.Instance?.SetBlackStartAlpha(black);
            yield return null;
        }
        GameHUDController.Instance?.SetBlackStartAlpha(0f);

        // Wait for the wake-up rise animation to complete (skippable with B)
        float safetyTimer = 4.0f;
        while (CamAnimRise != null && CamAnimRise.isPlaying && safetyTimer > 0f)
        {
            safetyTimer -= Time.deltaTime;
            yield return null;
        }

        FinishWakingUpImmediately();
    }

    private void FinishWakingUpImmediately()
    {
        if (CamAnimRise != null && CamAnimRise.isPlaying)
            CamAnimRise.Stop();

        WakingUp = false;
        BeganDay = true;
        GameHUDController.Instance?.ShowDayBanner(0, 0f);
        GameHUDController.Instance?.SetBlackStartAlpha(0f);
        GameHUDController.Instance?.SetMainHudVisible(true);

        if (Player != null)
        {
            var fps = Player.GetComponent<MobileFPS>();
            if (fps != null)
            {
                fps.isAllowedToMove = true;
                fps.AbleToMove = true;
                fps.CamK = true;
            }
            var ps = FindFirstObjectByType<PlayerStatus>();
            ps?.ResetDeathState();
        }

        EC?.SpawnGranny();
        EC?.SpawnGrandpa();
        EC?.SlendrinaSpawn();
    }

    public void DoorsClose()
    {
        if (Doors != null)
        {
            foreach (var d in Doors)
                d?.AttemptCloseNewDay();
        }
        if (AnimatedOnes != null)
        {
            foreach (var a in AnimatedOnes)
                a?.AttemptCloseNewDay();
        }
    }

    public void NoiseObjectsKilled()
    {
        EC?.MurderNoise1();
        EC?.MurderNoise2();
    }

    public void KillRagdolls()
    {
        foreach (var r in FindObjectsByType<RagdollPL>(FindObjectsSortMode.None))
            Destroy(r.gameObject);
        foreach (var r in FindObjectsByType<R_Granny>(FindObjectsSortMode.None))
            Destroy(r.gameObject);
        foreach (var r in FindObjectsByType<R_Grandpa>(FindObjectsSortMode.None))
            Destroy(r.gameObject);
        foreach (var r in FindObjectsByType<Freeze_Granny>(FindObjectsSortMode.None))
            Destroy(r.gameObject);
        foreach (var r in FindObjectsByType<Freeze_Grandpa>(FindObjectsSortMode.None))
            Destroy(r.gameObject);
        foreach (var r in FindObjectsByType<Crystal_Granny>(FindObjectsSortMode.None))
            Destroy(r.gameObject);
        foreach (var r in FindObjectsByType<Crystal_Grandpa>(FindObjectsSortMode.None))
            Destroy(r.gameObject);
    }

    public void DisableCaught()
    {
        if (CUnh1 != null) CUnh1.Hid = false;
        if (CUnh2 != null) CUnh2.Hid = false;
        RemoveRay?.StopAllCoroutines();
        if (RemoveRay != null)
        {
            RemoveRay.Trapped = false;
            RemoveRay.ValueClock = 0f;
        }
        GameHUDController.Instance?.SetBearTrapUI(false, 0f);
    }

    private void CamFOVReset()
    {
        if (CamN != null)
        {
            var cam = CamN.GetComponentInChildren<Camera>();
            if (cam != null) cam.fieldOfView = GameSettingsKeys.GetFovDegrees();
        }
    }

    public void PlayerBackInTheProperSpot()
    {
        if (Player == null || PositionPlayerBack == null) return;
        var cc = Player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        Player.transform.position = PositionPlayerBack.position;
        Player.transform.rotation = PositionPlayerBack.rotation;
        if (cc != null) cc.enabled = true;

        var fps = Player.GetComponent<MobileFPS>();
        fps?.ResetRotation();
        var pm = Player.GetComponent<PlayerMovement>();
        pm?.ResetVelocity();
    }
}
