using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.BoneControllers;

public class AI_Granny : MonoBehaviour
{
    [Header("Allies")]
    public AI_Grandpa Ally;

    [Header("Animation")]
    public Animation Anim;
    public AnimationClip Idle;
    public AnimationClip WalkAnim;
    public AnimationClip JumpscarePlayer;
    public AnimationClip UnderBed;
    public AnimationClip Search;
    public AnimationClip Shoot;
    public AnimationClip Stunned;

    [Header("Attacks")]
    public AudioSource JumpscareHit;
    public AudioSource JumpscareHitNM;
    public AudioSource JumpscareBed;
    public AudioSource HitSound;
    public float DistanceJumpscare = 2.1f;

    [Header("Floats")]
    public float Walk_Speed = 3.2f;
    public float Run_Speed = 4.6f;
    public float Walk_Anim = 1.0f;
    public float Run_Anim = 1.35f;

    [Header("Navigation")]
    public NavMeshAgent Agent;
    public Vector3 CurrentTarget;
    public int CurrentWaypoint;
    public List<Transform> Waypoints = new List<Transform>();
    public int WaypointNumb;
    public Transform Player;
    public BoneController BC;
    public Transform PlayerHead;
    public PlayerStatus PlayerStatus;
    public WindowJumping WJ;
    public Furniture Furni;
    public bool UnSeenPlayer;
    public Eyes_Granny EnemyVision;
    public bool IsDying;
    public GameObject NormalWeapon;
    public MeshRenderer RGBat;
    public GameObject slingshotWP;
    public bool EquippedWP;
    public bool Throwing;
    public float TimerShoot;
    public float TimerMaxShoot = 3.5f;
    public bool CaughtPlayer;
    public bool IsOpeningDoor;
    public bool IsSearching;
    public bool IsAngry;
    public bool IsFollowingSound;
    public bool IsChasing;
    public bool IsWalking;
    public bool IsIdle;
    public bool dizzy;
    public float timerDizzy;
    public float timerDizzyMax = 4f;
    public GameObject dizzyEffect;
    public float TimerNearNoise;
    public float TimerMaxNoise = 12f;
    public float TimerMaxNewNav = 2f;
    public float TimerChoosing;
    public float SearchTimer;
    public float MaxSearch = 3.5f;
    public AudioSource GrannyVoiceSource;
    public AudioClip[] VoiceLinesEnemy;
    public float DistanceFromNav;
    public float DistanceFromPlayer;
    public bool PlayerClose;
    public float coneAngle = 60f;
    public int rayCount = 5;
    public float DoorDistance = 2.2f;
    public float TimerDoorOpening;
    public float TimerMaxDoor = 0.7f;
    public bool CanOpenClosets;
    public bool InSecurityRoom;
    public float LockedDoorAttempts;
    public AudioClip LockedDoor;
    public TeddyHunt TH;
    public bool blastOn;
    public GameObject NoiseObj;
    public Transform OpenDoorRay;
    public string NoiseObjectTag = "noiseobject";
    public BGManager MusicBG;
    public ScreenEffects ScreenEffects;
    public bool TrapPregnant;
    public float TimerDropTrap;
    public float TimerMaxTrap = 22f;
    public float TimerAfterSearchTrap;
    public float TimerAfterSearchTrapMax = 12f;
    public GameObject BearTrap;
    public GameObject BearTrapNM;
    public Transform PointTrap;
    public float MaxTraps = 3f;
    public GameObject[] traps;
    public bool PlacingTrap;
    public bool NeedsToBirthTrap;
    public float DistanceRayPL = 2.2f;
    public Transform RayCheckP;
    public bool PlayerTouchedRay;
    public LayerMask LayerExP;
    public Transform BedCam1;
    public Transform BedCam2;
    public Transform BedCam3;
    public float TimerBedCaught;
    public float MaxBedCaughtTimer = 1.5f;
    public Vector3 PlayerPos;
    public Transform PlayerSpot;
    public EnemyController EC;
    public Paused Pause;
    public AudioSource FootstepS;
    public LayerMask LayerEx;
    public Vector3 DefaultRaycastDoors;
    public Transform catchTransform;

    [Header("Routines")]
    public GameObject DishesDone;
    public AnimationClip WashingDishes;
    public Transform SP_Dishes;
    public float TimerWashingDishes;
    public float TimerMaxDishes = 8f;
    public bool AtDishes;
    public GameObject PianoSing;
    public AnimationClip PianoKeyPressing;
    public Transform SP_Piano;
    public float TimerPianoSing;
    public float TimerMaxPiano = 8f;
    public bool AtPiano;
    public GameObject PianoDoor;

    private float _stuckTimer;
    private Vector3 _lastProgressPosition;
    private HeadLookController _headLook;

    private void Start()
    {
        if (Agent == null) Agent = GetComponent<NavMeshAgent>();

        EnsureHeadLookController();
        ApplyDifficultySettings();
        ApplyWeaponMode();
    }

    private void EnsureHeadLookController()
    {
        if (_headLook != null) return;
        GameObject host = BC != null ? BC.gameObject : gameObject;
        _headLook = host.GetComponent<HeadLookController>() ?? host.AddComponent<HeadLookController>();
        _headLook.Configure(transform);
    }

    private void ApplyDifficultySettings()
    {
        if (Agent == null) Agent = GetComponent<NavMeshAgent>();

        float runSpeed;
        float runAnim;
        float walkSpeed;
        float walkAnim;
        DistanceJumpscare = 2.1f;

        switch (DifficultyLevel.Rules)
        {
            case 0:
                runSpeed = 2.5f; runAnim = 1.25f; walkSpeed = 1.75f; walkAnim = 0.85f;
                TimerMaxShoot = 2f;
                break;
            case 2:
                runSpeed = 5f; runAnim = 2.5f; walkSpeed = 4f; walkAnim = 1.35f;
                TimerMaxShoot = 1f;
                break;
            case 3:
                runSpeed = 8.5f; runAnim = 4.25f; walkSpeed = 5.5f; walkAnim = 2.2f;
                TimerMaxShoot = 0.6f;
                break;
            case 4:
                runSpeed = 10.5f; runAnim = 5f; walkSpeed = 6.5f; walkAnim = 2.6f;
                TimerMaxShoot = 0.2f;
                DistanceJumpscare = 3.5f;
                break;
            default:
                runSpeed = 3.8f; runAnim = 1.9f; walkSpeed = 3.2f; walkAnim = 1f;
                TimerMaxShoot = 1.5f;
                break;
        }

        float scale = DifficultyLevel.SpeedScale;
        Run_Speed = runSpeed * scale;
        Run_Anim = runAnim * scale;
        float walkScale = DifficultyLevel.WalkSpeedScale;
        Walk_Speed = walkSpeed * walkScale;
        Walk_Anim = walkAnim * walkScale;

        if (DifficultyLevel.IsSlientlo && Agent != null)
        {
            Agent.acceleration = Mathf.Max(Agent.acceleration, Run_Speed * 8f);
            Agent.angularSpeed = Mathf.Max(Agent.angularSpeed, 720f);
        }
    }

    private void ApplyWeaponMode()
    {
        bool slingMode = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockGrannyWP, false) &&
                         GameSettingsKeys.GetBool(GameSettingsKeys.GrannyWeapon, false);
        EquippedWP = slingMode;
        if (NormalWeapon != null) NormalWeapon.SetActive(!slingMode);
        if (slingshotWP != null) slingshotWP.SetActive(slingMode);
        if (RGBat != null) RGBat.enabled = !slingMode;
    }

    private void SetLookTarget(Transform target)
    {
        EnsureHeadLookController();
        if (_headLook == null) return;

        bool canTrack = target != null && !CaughtPlayer && !IsDying && !dizzy && !Throwing &&
                        (IsChasing || (EnemyVision != null && EnemyVision.Seeing));
        _headLook.target = target;
        _headLook.trackingEnabled = canTrack;
    }

    private const float Still = 1e-10f;
    private bool Stationary => Agent != null && Agent.velocity.sqrMagnitude < Still;

    private void FixedUpdate()
    {
        if (Paused.IsPaused) return;
        if (Player == null || Agent == null || PlayerStatus == null) return;
        if (IsDying) return;

        if (dizzy)
        {
            UpdateDizzy();
            UpdateRoutineProps();
            UpdateHeldWeapon();
            return;
        }

        if (CaughtPlayer)
        {
            LookAtThings(BedTarget().gameObject, 15f);
            UpdateRoutineProps();
            UpdateHeldWeapon();
            return;
        }

        if (PlayerStatus.Killed)
        {
            SetAgentStopped(true);
            return;
        }

        if (!Agent.enabled) return;
        EnsureAgentOnNavMesh();
        if (!Agent.isOnNavMesh) return;

        DistanceFromPlayer = Vector3.Distance(transform.position, Player.position);
        PlayerClose = DistanceFromPlayer <= DistanceJumpscare;

        var falling = Player.GetComponent<FallingHolder>();
        bool blockedByFall = falling != null && (falling.isFalling || falling.isLanding);

        if (RayCheckP != null)
        {
            RayCheckP.LookAt(Player.position);
            Vector3 rayDir = RayCheckP.TransformDirection(Vector3.forward);
            PlayerTouchedRay = Physics.Raycast(RayCheckP.position, rayDir, out RaycastHit playerHit, DistanceRayPL, LayerExP) &&
                              playerHit.collider.CompareTag("Player");
        }
        else PlayerTouchedRay = false;

        if (PlayerClose && PlayerTouchedRay && !IsChasing && !PlayerStatus.HidingFromHouseEnemy)
            ChaseAction();

        CheckDoors();
        RefreshTraps();
        SetLookTarget(PlayerHead);

        var noise = FindNoiseObject();
        if (noise != null && !IsChasing && !IsAngry)
        {
            IsFollowingSound = true;
            IsWalking = false;
            IsIdle = false;
            IsSearching = false;
            ResetCertainTimer();
            NoiseObj = noise;
        }

        if (NeedsToBirthTrap)
        {
            TimerAfterSearchTrap += Time.deltaTime;
            if (TimerAfterSearchTrap >= TimerAfterSearchTrapMax)
            {
                PlacingTrap = true;
                NeedsToBirthTrap = false;
                TimerAfterSearchTrap = 0f;
            }
        }
        else TimerAfterSearchTrap = 0f;

        if (PlacingTrap)
        {
            TimerDropTrap += Time.deltaTime;
            if (TimerDropTrap >= TimerMaxTrap)
            {
                SpawnBearTrap();
                PlacingTrap = false;
                TimerDropTrap = 0f;
            }
        }
        else TimerDropTrap = 0f;

        if (IsAngry && !IsChasing) ChaseAction();

        if (FootstepS != null)
            FootstepS.volume = PlacingTrap || IsOpeningDoor ? FootstepS.volume - Time.deltaTime * 1.5f : 1f;

        bool slingshotEquipped = EquippedWP || (slingshotWP != null && slingshotWP.activeSelf);
        if (slingshotEquipped && !Throwing && EnemyVision != null && EnemyVision.Seeing && IsChasing &&
            !blockedByFall && !PlayerStatus.HidingUnderThings)
        {
            TimerShoot += Time.deltaTime;
            if (TimerShoot >= TimerMaxShoot)
            {
                TimerShoot = 0f;
                Throwing = true;
                StartCoroutine(SlingshotRockThrow());
            }
        }

        UpdateState();
        UpdateAnimation();

        if (!CaughtPlayer && Vector3.Distance(transform.position, Player.position) <= DistanceJumpscare &&
            IsChasing && !AllyCaughtPlayer && !Throwing && !(WJ != null && WJ.IsJumping) && !blockedByFall &&
            !PlayerStatus.HidingUnderThings && EnemyVision != null && EnemyVision.Seeing &&
            !PlayerStatus.InBed1 && !PlayerStatus.InBed2 && !PlayerStatus.InBed3)
        {
            Agent.speed = 0f;
            Agent.enabled = false;
            CaughtPlayer = true;
            PlayerStatus.GrannyCaughtYou();
            MurderNoiseObjs();
            SetLookTarget(null);
            if (BC != null) BC.enabled = false;
            if (MusicBG != null) MusicBG.GrannyHunting = false;
            if (ScreenEffects != null) ScreenEffects.NormalSee = false;
            if (JumpscareHit != null) JumpscareHit.Play();
            if (GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false) && JumpscareHitNM != null)
                JumpscareHitNM.Play();
            if (Ally != null && Ally.gameObject.activeSelf) Ally.StopAI();
            if (Anim != null && JumpscarePlayer != null) Anim.CrossFade(JumpscarePlayer.name);
            StartCoroutine(SmackTimer());
            AtDishes = false;
            AtPiano = false;
        }

        UpdateStuckRecovery();
        UpdateRoutineProps();
        UpdateHeldWeapon();
    }

    private bool AllyCaughtPlayer => Ally != null && Ally.CaughtPlayer;

    private Transform BedTarget()
    {
        if (PlayerStatus.InBed1 && BedCam1 != null) return BedCam1;
        if (PlayerStatus.InBed2 && BedCam2 != null) return BedCam2;
        if (PlayerStatus.InBed3 && BedCam3 != null) return BedCam3;
        return Player;
    }

    private void UpdateDizzy()
    {
        if (!blastOn)
        {
            PlayClip(Stunned, 1f);
        }
        else
        {
            PlayClipByName("Granny_Blast", 1f);
            if (timerDizzy >= 3.9f)
            {
                RecoverFromDizzy();
                return;
            }
        }

        timerDizzy += Time.deltaTime;
        if (timerDizzy >= timerDizzyMax) RecoverFromDizzy();
    }

    private void RecoverFromDizzy()
    {
        timerDizzy = 0f;
        dizzy = false;
        blastOn = false;
        if (dizzyEffect != null) dizzyEffect.SetActive(false);
        ResetAIDecision();
    }

    private void CheckDoors()
    {
        if (OpenDoorRay == null) return;

        bool found = false;
        float closest = float.PositiveInfinity;
        RaycastHit best = default;
        DoorLogic bestDoor = null;
        Animated bestAnimated = null;

        int rays = Mathf.Max(1, rayCount);
        for (int i = 0; i < rays; i++)
        {
            float angle = rays == 1 ? 0f : Mathf.Lerp(-coneAngle, coneAngle, (float)i / (rays - 1));
            Vector3 dir = Quaternion.AngleAxis(angle, OpenDoorRay.up) * OpenDoorRay.forward;
            if (!Physics.Raycast(OpenDoorRay.position, dir, out RaycastHit hit, DoorDistance, LayerEx)) continue;

            var door = hit.collider.GetComponentInParent<DoorLogic>();
            var animated = hit.collider.GetComponentInParent<Animated>();
            string hitName = hit.collider.gameObject.name;
            bool isDoor = door != null || animated != null || hitName == "MetalLockerDoor" || hitName == "ClosetDoor";
            if (isDoor && hit.distance < closest)
            {
                closest = hit.distance;
                best = hit;
                bestDoor = door;
                bestAnimated = animated;
                found = true;
            }
        }

        if (!found)
        {
            TimerDoorOpening = 0f;
            LockedDoorAttempts = 0f;
            IsOpeningDoor = false;
            SetAgentStopped(false);
            return;
        }

        string name = best.collider.gameObject.name;

        if (bestDoor != null && bestDoor.EnemyPassingThrough)
        {
            TimerDoorOpening = 0f;
            LockedDoorAttempts = 0f;
            IsOpeningDoor = false;
            SetAgentStopped(false);
            return;
        }

        if (bestDoor != null && bestDoor.Closed && !bestDoor.Locked)
        {
            IsOpeningDoor = true;
            TimerMaxDoor = 2f / DifficultyLevel.DoorSpeedScale;
            LockedDoorAttempts = 0f;
            TimerDoorOpening += Time.deltaTime;
            if (TimerDoorOpening >= TimerMaxDoor)
            {
                bestDoor.OpeningClosingAttempts();
                TimerDoorOpening = 0f;
            }
            return;
        }

        if (bestDoor != null && bestDoor.Locked && !IsSearching && name != "SubwayCrowbarRoomDoor" &&
            name != "ShedDoorMovable" && name != "PrisonerDoor_2")
        {
            TimerDoorOpening += Time.deltaTime * 1.5f * DifficultyLevel.DoorSpeedScale;
            IsOpeningDoor = true;
            SetAgentStopped(true);
            var swing = best.collider.GetComponentInParent<Animation>();
            int attempt = TimerDoorOpening > .8f && LockedDoorAttempts == 0f ? 1
                : TimerDoorOpening > 1.6f && LockedDoorAttempts == 1f ? 2
                : TimerDoorOpening > 2.4f && LockedDoorAttempts == 2f ? 3 : 0;
            if (attempt != 0)
            {
                LockedDoorAttempts = attempt;
                if (swing == null || !swing.isPlaying) bestDoor.OpeningClosingAttempts();
            }
            else if (TimerDoorOpening > 4.3f && LockedDoorAttempts == 3f)
            {
                TimerDoorOpening = 0f;
                LockedDoorAttempts = 0f;
                if (swing == null || !swing.isPlaying)
                {
                    if (bestDoor.LockpickAvailable)
                    {
                        bestDoor.EnemyOpeningFromLockState();
                        IsOpeningDoor = false;
                        SetAgentStopped(false);
                    }
                    else
                    {
                        bestDoor.UnlockDoor(true);
                    }
                }
            }
            return;
        }

        bool closet = name == "MetalLockerDoor" || name == "ClosetDoor";
        if (closet && bestAnimated != null && bestAnimated.Closed && CanOpenClosets)
        {
            IsOpeningDoor = true;
            TimerMaxDoor = 1f / DifficultyLevel.DoorSpeedScale;
            LockedDoorAttempts = 0f;
            TimerDoorOpening += Time.deltaTime;
            SetAgentStopped(true);
            if (TimerDoorOpening >= TimerMaxDoor)
            {
                bestAnimated.OpeningClosingAttempts();
                TimerDoorOpening = 0f;
            }
            return;
        }

        SetAgentStopped(closet && bestAnimated != null && bestAnimated.Closed && IsChasing);
        TimerDoorOpening = 0f;
        IsOpeningDoor = false;
    }

    private void UpdateState()
    {
        if (IsChasing && !CaughtPlayer)
        {
            if (ScreenEffects != null) ScreenEffects.NormalSee = true;
            CurrentTarget = PlayerSpot != null ? PlayerSpot.position : Player.position;
            bool shouldTrackHead = EnemyVision != null && (EnemyVision.IsChasing || EnemyVision.Seeing);
            if (shouldTrackHead)
            {
                if (MusicBG != null) MusicBG.GrannyHunting = true;
                if (BC != null) BC.enabled = !Throwing;
            }
            else if (BC != null)
            {
                BC.enabled = false;
            }

            IsWalking = false;
            IsIdle = false;
            IsFollowingSound = false;
            MoveTo(HiddenPlayerTarget());

            if (UnSeenPlayer && !IsAngry && EnemyVision != null && !EnemyVision.PlayerSpotted && Stationary &&
                !IsOpeningDoor && Vector3.Distance(transform.position, Agent.destination) <= (Agent.isStopped ? 5f : 2.5f))
                EnemyVision.TimerStopVision = 100f;

            if (EnemyVision != null && !EnemyVision.PlayerSpotted && !IsAngry) TimerBedCaught = 0f;
            else if (Stationary && Vector3.Distance(transform.position, Player.position) <= 2.5f &&
                     (PlayerStatus.InBed1 || PlayerStatus.InBed2 || PlayerStatus.InBed3))
            {
                TimerBedCaught += Time.deltaTime;
                if (TimerBedCaught >= MaxBedCaughtTimer && !AllyCaughtPlayer)
                {
                    IsChasing = false;
                    TimerBedCaught = 0f;
                    Agent.baseOffset = 0f;
                    if (BC != null) BC.enabled = false;
                    if (MusicBG != null) MusicBG.GrannyHunting = false;
                    if (ScreenEffects != null) ScreenEffects.NormalSee = false;
                    PlayerStatus.GrannyCaughtYouBed();
                    if (JumpscareBed != null) JumpscareBed.Play();
                    if (Anim != null && UnderBed != null) Anim.Play(UnderBed.name);
                    CaughtPlayer = true;
                    if (Ally != null && Ally.gameObject.activeSelf) Ally.StopAI();
                }
            }

            Agent.speed = !IsOpeningDoor && !Throwing ? Run_Speed : 0f;
            MurderNoiseObjs();
            TimerNearNoise = 0f;
            AtDishes = false;
            AtPiano = false;
        }
        else if (IsIdle && !IsAngry && !CaughtPlayer)
        {
            TimerChoosing += Time.deltaTime;
            PlayClip(Idle, 1f);
            if (TimerChoosing < TimerMaxNewNav) return;
            TimerChoosing = 0f;
            ChooseWaypoint();
            AtDishes = false;
            AtPiano = false;
        }
        else if (IsSearching && !IsAngry && !CaughtPlayer)
        {
            Agent.speed = 0f;
            if (Stationary)
            {
                SearchTimer += Time.deltaTime;
                TimerNearNoise = 0f;
                PlayClip(Search, 1f);
                if (SearchTimer >= MaxSearch)
                {
                    SearchTimer = 0f;
                    IsSearching = false;
                    if (TrapPregnant && CountTraps() < Mathf.RoundToInt(MaxTraps)) NeedsToBirthTrap = true;
                    if (Furni != null) Furni.CleanUp();
                    SpeakEnemy();
                    ChooseWaypoint();
                }
            }
            AtPiano = false;
            AtDishes = false;
        }
        else if (IsFollowingSound && !IsAngry && !CaughtPlayer)
        {
            IsWalking = false;
            if (NoiseObj != null) CurrentTarget = NoiseObj.transform.position;
            MoveTo(CurrentTarget);
            Agent.speed = IsOpeningDoor ? 0f : Run_Speed;

            if (Vector3.Distance(transform.position, CurrentTarget) > DistanceFromNav)
            {
                TimerNearNoise = 0f;
            }
            else
            {
                TimerNearNoise += Time.deltaTime;
                if (TimerNearNoise >= TimerMaxNoise)
                {
                    IsFollowingSound = false;
                    IsSearching = true;
                    if (NoiseObj != null) MurderNoiseObjs();
                    TimerNearNoise = 0f;
                }
            }
            AtDishes = false;
            AtPiano = false;
        }
        else if (IsWalking)
        {
            if (IsFollowingSound || IsAngry) return;
            Agent.speed = !IsOpeningDoor && !PlacingTrap ? Walk_Speed : 0f;
            PlayClip(WalkAnim, Walk_Anim);
            MoveTo(CurrentTarget);
            if (Vector3.Distance(transform.position, CurrentTarget) > DistanceFromNav) return;

            string nav = CurrentWaypointName();
            if (nav == "grannyNav5" && SP_Dishes != null)
            {
                IsWalking = false;
                TimerWashingDishes = 0f;
                AtDishes = true;
                transform.position = SP_Dishes.position;
                transform.rotation = SP_Dishes.rotation;
            }
            else if (nav == "grannyNav3" && NormalWeapon != null && NormalWeapon.activeSelf && SP_Piano != null)
            {
                IsWalking = false;
                TimerPianoSing = 0f;
                AtPiano = true;
                transform.position = SP_Piano.position;
                transform.rotation = SP_Piano.rotation;
            }
            else
            {
                IsWalking = false;
                IsIdle = true;
                AtDishes = false;
                AtPiano = false;
            }
        }
        else if (AtDishes && !IsChasing && !IsFollowingSound && !IsSearching)
        {
            Agent.speed = 0f;
            PlayClip(WashingDishes, 1f);
            TimerWashingDishes += Time.deltaTime;
            if (TimerWashingDishes < TimerMaxDishes) return;
            TimerWashingDishes = 0f;
            AtDishes = false;
            ChooseWaypoint();
        }
        else if (AtPiano && !IsChasing && !IsFollowingSound && !IsSearching)
        {
            Agent.speed = 0f;
            PlayClip(PianoKeyPressing, 1f);

            if (PianoDoor != null && PianoDoor.name == "PianoSecondFloorOpenable")
            {
                var pianoAnim = PianoDoor.GetComponent<Animation>();
                if (pianoAnim != null) pianoAnim.Play("PianoOpen");
                var pianoAudio = PianoDoor.GetComponent<AudioSource>();
                if (pianoAudio != null) pianoAudio.Play();
                PianoDoor.name = "PianoOpened";
                var interactive = PianoDoor.GetComponent<Interactive>();
                if (interactive != null) interactive.enabled = false;
            }

            TimerPianoSing += Time.deltaTime;
            if (TimerPianoSing < TimerMaxPiano) return;
            TimerPianoSing = 0f;
            AtPiano = false;
            ChooseWaypoint();
        }
    }

    private void UpdateAnimation()
    {
        if (Stationary)
        {
            if (CaughtPlayer || AtDishes || AtPiano) return;
            if (!IsChasing)
            {
                if (!IsIdle && !IsWalking && !IsOpeningDoor && !IsFollowingSound && IsSearching) PlayClip(Search, 1f);
                else PlayClip(Idle, 1f);
                return;
            }

            if (!Throwing) PlayClip(Idle, 1f);
            else LookAtThings(Player.gameObject, 15f);
            if (!IsOpeningDoor && !Throwing) LookAtThings(BedTarget().gameObject, 15f);
            return;
        }

        if (IsWalking && !PlacingTrap)
        {
            PlayClip(WalkAnim, Walk_Anim);
        }
        else if (IsFollowingSound || IsSearching || (IsChasing && !Throwing))
        {
            PlayClip(WalkAnim, Run_Anim);
        }
        else if (IsChasing) LookAtThings(Player.gameObject, 15f);
    }

    private void UpdateStuckRecovery()
    {
        if (Agent == null || !Agent.enabled || !Agent.isOnNavMesh)
        {
            _stuckTimer = 0f;
            _lastProgressPosition = transform.position;
            return;
        }

        if (IsOpeningDoor || Throwing || PlacingTrap || !(IsChasing || IsFollowingSound || IsWalking))
        {
            _stuckTimer = 0f;
            _lastProgressPosition = transform.position;
            return;
        }

        if ((transform.position - _lastProgressPosition).sqrMagnitude > 0.0025f)
        {
            _lastProgressPosition = transform.position;
            _stuckTimer = 0f;
            return;
        }

        _stuckTimer += Time.fixedDeltaTime;
        if (_stuckTimer < 2.5f) return;

        _stuckTimer = 0f;
        _lastProgressPosition = transform.position;
        RecoverFromStuck();
    }

    private void RecoverFromStuck()
    {
        if (IsChasing)
        {
            TrySetNavDestination(HiddenPlayerTarget(), 4f);
            return;
        }

        if (IsFollowingSound)
        {
            if (NoiseObj != null && TrySetNavDestination(NoiseObj.transform.position, 3f)) return;
            IsFollowingSound = false;
            IsSearching = true;
            IsWalking = false;
            TimerNearNoise = 0f;
            return;
        }

        if (IsWalking) ChooseWaypoint();
    }

    private void UpdateRoutineProps()
    {
        if (DishesDone != null) DishesDone.SetActive(AtDishes);
        if (PianoSing != null) PianoSing.SetActive(AtPiano);
    }

    private void UpdateHeldWeapon()
    {
        if (slingshotWP == null) return;
        bool holding = !dizzy && !IsDying;
        var col = slingshotWP.GetComponent<Collider>();
        if (col != null) col.enabled = !holding;
        int layer = LayerMask.NameToLayer(holding ? "Enemy" : "Item");
        if (layer >= 0) slingshotWP.layer = layer;
    }

    public void BlastedOffSoul()
    {
        Halt();
        if (Agent != null) Agent.enabled = false;
        PlayClipByName("Granny_Blast", 1f);
        timerDizzy = 0f;
        dizzy = true;
        if (EnemyVision != null)
        {
            EnemyVision.IsChasing = false;
            EnemyVision.enabled = false;
        }
        IsDying = false;
        timerDizzyMax = 14f;
        blastOn = true;
        ApplyDifficultySettings();
    }

    public void HitWithStone(bool effectOn)
    {
        if (effectOn && dizzyEffect != null) dizzyEffect.SetActive(true);
        if (dizzy) return;
        Halt();
        if (Agent != null) Agent.enabled = false;
        timerDizzy = 0f;
        dizzy = true;
        PlayClip(Stunned, 1f);
        if (EnemyVision != null)
        {
            EnemyVision.IsChasing = false;
            EnemyVision.enabled = false;
        }
        IsDying = false;
        AtDishes = false;
        AtPiano = false;
    }

    private void Halt()
    {
        MurderNoiseObjs();
        TimerNearNoise = 0f;
        SetLookTarget(null);
        if (BC != null) BC.enabled = false;
        if (MusicBG != null) MusicBG.GrannyHunting = false;
        IsChasing = false;
        IsSearching = false;
        IsFollowingSound = false;
        Throwing = false;
        IsOpeningDoor = false;
        UnSeenPlayer = false;
        if (ScreenEffects != null) ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
    }

    public void DeadDisable()
    {
        Halt();
        if (EnemyVision != null)
        {
            EnemyVision.IsChasing = false;
            EnemyVision.enabled = false;
        }
        SetAgentStopped(true);
        if (Agent != null) Agent.enabled = false;
        AtDishes = false;
        AtPiano = false;
        IsDying = true;
        gameObject.SetActive(false);
    }

    public void StopAI()
    {
        Halt();
        if (Agent != null) Agent.enabled = false;
        PlayClip(Idle, 1f);
        if (EnemyVision != null) EnemyVision.enabled = false;
        CaughtPlayer = true;
        IsDying = false;
        dizzy = false;
        AtDishes = false;
        AtPiano = false;
    }

    public void ResetAIDecision()
    {
        StopAllCoroutines();
        MurderNoiseObjs();

        CaughtPlayer = false;
        IsDying = false;
        dizzy = false;
        blastOn = false;
        IsChasing = false;
        IsFollowingSound = false;
        IsSearching = false;
        IsOpeningDoor = false;
        IsWalking = false;
        IsIdle = false;
        Throwing = false;
        UnSeenPlayer = false;
        PlacingTrap = false;
        NeedsToBirthTrap = false;
        TimerShoot = 0f;
        TimerNearNoise = 0f;
        TimerDoorOpening = 0f;
        LockedDoorAttempts = 0f;
        TimerChoosing = 0f;
        SearchTimer = 0f;
        TimerBedCaught = 0f;
        TimerAfterSearchTrap = 0f;
        TimerDropTrap = 0f;
        timerDizzy = 0f;
        AtDishes = false;
        AtPiano = false;
        if (dizzyEffect != null) dizzyEffect.SetActive(false);

        if (Agent != null)
        {
            Agent.enabled = true;
            if (Agent.isOnNavMesh) Agent.isStopped = false;
        }

        if (EnemyVision != null)
        {
            EnemyVision.enabled = true;
            EnemyVision.IsChasing = false;
            EnemyVision.PlayerSpotted = false;
            EnemyVision.TimerStopVision = 0f;
        }

        ApplyDifficultySettings();
        PlayClip(Idle, 1f);
        EnsureAgentOnNavMesh();
        ChooseWaypoint();
    }

    private IEnumerator SlingshotRockThrow()
    {
        if (Agent != null && Agent.isOnNavMesh) Agent.isStopped = true;
        LookAtThings(Player.gameObject, 12f);
        PlayClipByName("Granny_Shoot", 1f);
        yield return new WaitForSeconds(0.45f);

        var shooter = GetComponentInChildren<ShootLogicGranny>();
        if (shooter != null) shooter.ShootStone(1);

        yield return new WaitForSeconds(0.55f);
        if (Agent != null && Agent.isOnNavMesh && !IsDying) Agent.isStopped = false;
        Throwing = false;
    }

    public void ChaseAction()
    {
        IsFollowingSound = false;
        IsChasing = true;
        TimerChoosing = 0f;
        SearchTimer = 0f;
        TimerBedCaught = 0f;
        IsSearching = false;
        IsWalking = false;
        IsIdle = false;
    }

    public void StopChase()
    {
        MurderNoiseObjs();
        if (EnemyVision != null) EnemyVision.IsChasing = false;
        TimerNearNoise = 0f;
        SetLookTarget(null);
        if (BC != null) BC.enabled = false;
        if (MusicBG != null) MusicBG.GrannyHunting = false;
        IsFollowingSound = false;
        IsChasing = false;
        IsSearching = true;
        IsWalking = false;
        if (ScreenEffects != null) ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
    }

    public void LookAtThings(GameObject ThatThing, float RotateSpeed)
    {
        if (ThatThing == null) return;
        Vector3 to = ThatThing.transform.position - transform.position;
        to.y = 0f;
        if (to.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * RotateSpeed);
    }

    public void SpeakEnemy()
    {
        if (GrannyVoiceSource == null || VoiceLinesEnemy == null || VoiceLinesEnemy.Length == 0 || GrannyVoiceSource.isPlaying)
            return;
        AudioClip clip = VoiceLinesEnemy[Random.Range(0, VoiceLinesEnemy.Length)];
        if (clip != null) GrannyVoiceSource.PlayOneShot(clip);
    }

    public void MurderNoiseObjs()
    {
        if (string.IsNullOrEmpty(NoiseObjectTag)) return;
        foreach (var noise in GameObject.FindGameObjectsWithTag(NoiseObjectTag))
            if (noise != null && noise != gameObject) Destroy(noise);
    }

    public void ResetCertainTimer()
    {
        TimerChoosing = 0f;
        TimerBedCaught = 0f;
    }

    public void ChooseWaypoint()
    {
        if (Agent != null && Agent.enabled) EnsureAgentOnNavMesh();
        if (Waypoints == null || Waypoints.Count == 0 || Agent == null || !Agent.enabled || !Agent.isOnNavMesh)
        {
            IsWalking = false;
            IsIdle = true;
            return;
        }

        int count = Waypoints.Count;
        int start = Random.Range(0, count);
        for (int i = 0; i < count; i++)
        {
            int index = (start + i) % count;
            if (count > 1 && index == CurrentWaypoint) continue;

            Transform point = Waypoints[index];
            if (point == null) continue;
            if (!NavMesh.SamplePosition(point.position, out NavMeshHit hit, 2f, NavMesh.AllAreas)) continue;

            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(transform.position, hit.position, NavMesh.AllAreas, path)) continue;
            if (path.status != NavMeshPathStatus.PathComplete) continue;
            if (!Agent.SetDestination(hit.position)) continue;

            CurrentWaypoint = index;
            WaypointNumb = index;
            CurrentTarget = hit.position;
            Agent.isStopped = false;
            IsSearching = false;
            IsWalking = true;
            IsIdle = false;
            return;
        }

        Agent.ResetPath();
        CurrentTarget = transform.position;
        IsWalking = false;
        IsIdle = true;
        TimerChoosing = 0f;
    }

    private string CurrentWaypointName()
    {
        if (Waypoints == null || CurrentWaypoint < 0 || CurrentWaypoint >= Waypoints.Count) return string.Empty;
        Transform point = Waypoints[CurrentWaypoint];
        return point != null ? point.gameObject.name : string.Empty;
    }

    private Vector3 HiddenPlayerTarget()
    {
        if (!PlayerStatus.HidingUnderThings)
            return PlayerSpot != null ? PlayerSpot.position : Player.position;

        if (PlayerStatus.InBed1 && BedCam1 != null) return BedCam1.position;
        if (PlayerStatus.InBed2 && BedCam2 != null) return BedCam2.position;
        if (PlayerStatus.InBed3 && BedCam3 != null) return BedCam3.position;
        if (PlayerPos.sqrMagnitude > 0.0001f) return PlayerPos;
        return Player.position;
    }

    private bool MoveTo(Vector3 target)
    {
        if (Agent == null || !Agent.enabled || !Agent.isOnNavMesh) return false;
        return Agent.SetDestination(target);
    }

    private bool TrySetNavDestination(Vector3 target, float sampleRadius)
    {
        if (Agent == null || !Agent.enabled || !Agent.isOnNavMesh) return false;
        if (!NavMesh.SamplePosition(target, out NavMeshHit hit, sampleRadius, NavMesh.AllAreas)) return false;
        var path = new NavMeshPath();
        if (!NavMesh.CalculatePath(transform.position, hit.position, NavMesh.AllAreas, path)) return false;
        if (path.status != NavMeshPathStatus.PathComplete) return false;
        Agent.isStopped = false;
        return Agent.SetDestination(hit.position);
    }

    private void SetAgentStopped(bool stopped)
    {
        if (Agent != null && Agent.enabled && Agent.isOnNavMesh) Agent.isStopped = stopped;
    }

    private void EnsureAgentOnNavMesh()
    {
        if (Agent == null || !Agent.enabled || Agent.isOnNavMesh) return;
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            Agent.Warp(hit.position);
    }

    private void RefreshTraps()
    {
        try
        {
            traps = GameObject.FindGameObjectsWithTag("BearTrapActivated");
        }
        catch
        {
            traps = new GameObject[0];
        }
    }

    private int CountTraps()
    {
        return traps != null ? traps.Length : 0;
    }

    private void SpawnBearTrap()
    {
        bool nightmare = GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false);
        GameObject prefab = nightmare && BearTrapNM != null ? BearTrapNM : BearTrap;
        if (prefab == null || PointTrap == null) return;
        Instantiate(prefab, PointTrap.position, PointTrap.rotation);
    }

    private GameObject FindNoiseObject()
    {
        if (string.IsNullOrEmpty(NoiseObjectTag)) return null;
        try
        {
            return GameObject.FindGameObjectWithTag(NoiseObjectTag);
        }
        catch
        {
            return null;
        }
    }

    private IEnumerator SmackTimer()
    {
        yield return new WaitForSeconds(.72f);
        if (HitSound != null) HitSound.Play();
        PlayerStatus.KnockDeath();
        yield return new WaitForSeconds(.3f);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player")) PlayerClose = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerClose = false;
        TimerBedCaught = 0f;
    }

    private void PlayClip(AnimationClip clip, float speed)
    {
        if (Anim == null || clip == null) return;
        AnimationState state = Anim[clip.name];
        if (state == null) return;
        state.speed = speed;
        if (!Anim.IsPlaying(clip.name)) Anim.CrossFade(clip.name, 0.15f);
    }

    private void PlayClipByName(string clipName, float speed)
    {
        if (Anim == null || string.IsNullOrEmpty(clipName)) return;
        AnimationState state = Anim[clipName];
        if (state == null) return;
        state.speed = speed;
        if (!Anim.IsPlaying(clipName)) Anim.CrossFade(clipName, 0.15f);
    }

    public void SetNewBoneControllerStare(Transform t)
    {
        EnsureHeadLookController();
        if (_headLook != null)
        {
            _headLook.target = t;
            _headLook.trackingEnabled = t != null;
        }
        if (BC != null) BC.enabled = t != null;
    }
}
