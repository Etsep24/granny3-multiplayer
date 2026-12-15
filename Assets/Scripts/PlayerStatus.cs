using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Granny3OSP.UI;

public class PlayerStatus : MonoBehaviour
{
    public GameObject Player;
    public PickRay PickRay;
    public Days Days;
    public GameObject TimerUI;
    public float TimerCurrentRun;
    public GameObject UIMain;
    public GameObject TextUI;
    public GameObject RagdollPlayer;
    public Transform SpawnRagdollPos;
    public Transform SpawnRagdollPos2;
    public GameObject BloodSpatterHit;
    public bool CanBloodSpatter = true;
    public ScreenEffects ScreenEffects;

    [Header("Death Sequence")]
    public float DeathHoldDuration = 2.5f;
    public float DeathFadeDuration = 1.6f;
    public bool IsJumpscared;
    public bool Killed;
    public AudioClip SoundHurt;
    public bool lookAtAlligator;
    public bool LookAtGranny;
    public bool LookAtGrandpa;
    public float LookSpeed = 12f;
    public GameObject PauseSet;
    public Transform alligatorPLook;
    public GameObject GrannyPLook;
    public GameObject GrandpaPLook;
    public GameObject Camera;
    public GameObject CameraPivot;
    public Vector3 FinalLookDirection;
    public float MaxFOV = 70f;
    public float SpeedFOVFade = 5f;
    public Camera PlayerCam;

    [Header("HidingSpots")]
    public bool HidingFromMom;
    public bool HidingUnderThings;
    public bool HidingInClosets;
    public bool HidingFromHouseEnemy;
    public GameObject TeddyHand;
    public bool HasTeddy;
    public bool HasTrainTicket;
    public bool InBed1;
    public bool InBed2;
    public bool InBed3;
    public BedHide BedHide1;
    public BedHide BedHide2;
    public BedHide BedHide3;
    public Transform BedCam1;
    public Transform BedCam2;
    public Transform BedCam3;
    public GameObject Granny;
    public GameObject Grandpa;
    public TeddyHunt TH;
    public EnemyController EC;
    public GameObject E1;
    public GameObject E2;
    public Escapes Escapedo;
    public ClosetUnhid CUnh1;
    public ClosetUnhid CUnh2;
    public ClosetUnhid CUnh3;
    public ClosetUnhid CUnh4;
    public bool TimerStopped;
    public Animation ShakeAnim;
    public Eyes_Granny EyesGranny;
    public Eyes_Grandpa EyesGrandpa;

    private bool _timerVisible;
    private AudioSource _localAudio;
    private Coroutine _deathRoutine;
    private Coroutine _jumpscareFallbackRoutine;
    private bool _deathFinalized;
    private readonly List<GameObject> _spawnedBlood = new List<GameObject>();

    private void Start()
    {
        _localAudio = GetComponent<AudioSource>();
        if (Player != null)
        {
            var pi = Player.GetComponent<PlayerInteraction>();
            if (pi != null) pi.Initialize(this);
        }
    }

    private void Update()
    {
        if (Paused.IsPaused) return;

        if (!TimerStopped && (Days == null || !Days.WakingUp))
            TimerCurrentRun += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.L))
        {
            _timerVisible = !_timerVisible;
            GameHUDController.Instance?.SetTimerVisible(_timerVisible);
        }

        if (_timerVisible)
        {
            int mins = Mathf.FloorToInt(TimerCurrentRun / 60f);
            float secs = TimerCurrentRun % 60f;
            GameHUDController.Instance?.SetTimerText($"{mins:00}:{secs:00.000}");
        }

        if (HasTeddy && TH != null && !TH.AlreadyHunted)
        {
            TH.AlreadyHunted = true;
            TH.NeedPlay = true;
        }
    }

    public void GrantTrainTicket()
    {
        HasTrainTicket = true;
        GameHUDController.Instance?.SetTicketUI(true, false);
    }

    public void ConsumeTrainTicket()
    {
        HasTrainTicket = false;
        GameHUDController.Instance?.SetTicketUI(false, false);
    }

    public void PlayerGettingStopped()
    {
        var fps = Player != null ? Player.GetComponent<MobileFPS>() : null;
        if (fps != null)
        {
            fps.AbleToMove = false;
            fps.isAllowedToMove = false;
        }
        var crouch = Player != null ? Player.GetComponent<CrouchHolder>() : null;
        crouch?.CrouchStopJumpscare();
        PickRay?.DeathAction();
    }

    public void DamageFeet()
    {
        if (ScreenEffects != null) ScreenEffects.HurtPlayer();
        if (_localAudio != null && SoundHurt != null) _localAudio.PlayOneShot(SoundHurt);
    }

    public void DamageSpider()
    {
        if (ScreenEffects != null) ScreenEffects.HurtPlayer();
        if (_localAudio != null && SoundHurt != null) _localAudio.PlayOneShot(SoundHurt);
    }

    public void SquidDeath()
    {
        if (Killed || _deathFinalized) return;
        Killed = true;
        IsJumpscared = true;
        lookAtAlligator = true;
        if (Escapedo != null) Escapedo.DiedOnce = true;
        PlayerGettingStopped();
        GameHUDController.Instance?.SetBitenVisible(true);
        FinalizeDeath(false, false);
    }

    public void GrannyCaughtYou()
    {
        if (Killed || IsJumpscared) return;
        IsJumpscared = true;
        LookAtGranny = true;
        LookAtGrandpa = false;
        lookAtAlligator = false;
        if (Escapedo != null) Escapedo.DiedOnce = true;
        PlayerGettingStopped();
        SpawnBloodSpatter();
        StartMeleeJumpscareFallback();
    }

    public void GrannyCaughtYouBed()
    {
        if (Killed || _deathFinalized) return;
        Killed = true;
        IsJumpscared = true;
        if (Escapedo != null) Escapedo.DiedOnce = true;
        PlayerGettingStopped();
        SpawnBloodSpatter();
        FinalizeDeath(false, true);
    }

    public void GrandpaCaughtYou()
    {
        if (Killed || IsJumpscared) return;
        IsJumpscared = true;
        LookAtGranny = false;
        LookAtGrandpa = true;
        lookAtAlligator = false;
        if (Escapedo != null) Escapedo.DiedOnce = true;
        PlayerGettingStopped();
        SpawnBloodSpatter();
        StartMeleeJumpscareFallback();
    }

    public void GrandpaCaughtYouBed()
    {
        if (Killed || _deathFinalized) return;
        Killed = true;
        IsJumpscared = true;
        if (Escapedo != null) Escapedo.DiedOnce = true;
        PlayerGettingStopped();
        SpawnBloodSpatter();
        FinalizeDeath(false, true);
    }

    public void GunshotDeath()
    {
        if (Killed || _deathFinalized) return;
        Killed = true;
        IsJumpscared = true;
        LookAtGranny = false;
        LookAtGrandpa = true;
        lookAtAlligator = false;
        if (Escapedo != null) Escapedo.DiedOnce = true;
        PlayerGettingStopped();
        FinalizeDeath(false, false);
    }

    public void KnockDeath()
    {
        if (_deathFinalized) return;
        if (!Killed)
        {
            Killed = true;
            IsJumpscared = true;
            if (Escapedo != null) Escapedo.DiedOnce = true;
            PlayerGettingStopped();
        }
        FinalizeDeath(false, false);
    }

    public void NormalDeath(bool electric)
    {
        if (Killed || _deathFinalized) return;
        Killed = true;
        IsJumpscared = true;
        if (Escapedo != null) Escapedo.DiedOnce = true;
        PlayerGettingStopped();
        FinalizeDeath(electric, false);
    }

    public void SpawnRagdoll() => SpawnRagdoll(false);

    private void FinalizeDeath(bool electric, bool inBed)
    {
        if (_deathFinalized) return;
        _deathFinalized = true;

        if (_jumpscareFallbackRoutine != null)
        {
            StopCoroutine(_jumpscareFallbackRoutine);
            _jumpscareFallbackRoutine = null;
        }

        SpawnRagdoll(electric);
        GameHUDController.Instance?.SetPlayerHitVisible(true);

        if (_deathRoutine != null) StopCoroutine(_deathRoutine);
        _deathRoutine = StartCoroutine(DeathSequence(inBed));
    }

    private void StartMeleeJumpscareFallback()
    {
        if (_jumpscareFallbackRoutine != null) StopCoroutine(_jumpscareFallbackRoutine);
        _jumpscareFallbackRoutine = StartCoroutine(MeleeJumpscareFallbackRoutine());
    }

    private IEnumerator MeleeJumpscareFallbackRoutine()
    {
        // Guard against AI disable/reset interrupting SmackTimer before KnockDeath runs.
        yield return new WaitForSeconds(1.5f);
        _jumpscareFallbackRoutine = null;
        if (!_deathFinalized && IsJumpscared)
            KnockDeath();
    }

    private void SpawnRagdoll(bool electric)
    {
        if (RagdollPlayer == null) return;
        Transform sp = SpawnRagdollPos != null ? SpawnRagdollPos : (Player != null ? Player.transform : transform);
        var rag = Instantiate(RagdollPlayer, sp.position, sp.rotation);
        var rp = rag.GetComponent<RagdollPL>();
        if (rp != null)
        {
            rp.CameraPlayer = Camera;
            rp.ManagerPL = gameObject;
            if (electric && rp.ElectricSparkles != null)
                rp.ElectricSparkles.SetActive(true);
        }
    }

    private void SpawnBloodSpatter()
    {
        if (!CanBloodSpatter || BloodSpatterHit == null || Player == null) return;
        SpawnTrackedBloodEffect(BloodSpatterHit, Player.transform.position + Vector3.up);
    }

    public GameObject SpawnTrackedBloodEffect(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return null;
        var fx = Instantiate(prefab, position, Quaternion.identity);
        if (fx != null) _spawnedBlood.Add(fx);
        return fx;
    }

    private IEnumerator DeathSequence(bool inBed)
    {
        yield return new WaitForSeconds(Mathf.Max(0f, DeathHoldDuration));

        float elapsed = 0f;
        float duration = Mathf.Max(0.05f, DeathFadeDuration);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            GameHUDController.Instance?.SetBlackStartAlpha(Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        GameHUDController.Instance?.SetBlackStartAlpha(1f);
        HideDeathVisuals();
        if (inBed) ExitAllBeds();

        _deathRoutine = null;
        AdvanceDayOrGameOver();
    }

    private void ExitAllBeds()
    {
        BedHide1?.ForceExitBed();
        BedHide2?.ForceExitBed();
        BedHide3?.ForceExitBed();
        InBed1 = InBed2 = InBed3 = false;
        HidingFromHouseEnemy = false;
    }

    public void ClearDeathVisuals()
    {
        HideDeathVisuals();
    }

    public void ResetDeathState()
    {
        if (_deathRoutine != null)
        {
            StopCoroutine(_deathRoutine);
            _deathRoutine = null;
        }
        if (_jumpscareFallbackRoutine != null)
        {
            StopCoroutine(_jumpscareFallbackRoutine);
            _jumpscareFallbackRoutine = null;
        }

        Killed = false;
        IsJumpscared = false;
        LookAtGranny = LookAtGrandpa = lookAtAlligator = false;
        _deathFinalized = false;
        HideDeathVisuals();
    }

    private void HideDeathVisuals()
    {
        GameHUDController.Instance?.SetPlayerHitVisible(false);
        GameHUDController.Instance?.SetBitenVisible(false);
        ScreenEffects?.ClearBloodImmediate();

        for (int i = _spawnedBlood.Count - 1; i >= 0; i--)
            if (_spawnedBlood[i] != null) Destroy(_spawnedBlood[i]);
        _spawnedBlood.Clear();
    }

    private void AdvanceDayOrGameOver()
    {
        LookAtGranny = LookAtGrandpa = lookAtAlligator = false;
        IsJumpscared = false;
        if (Days != null)
            Days.StartNew();
    }
}
