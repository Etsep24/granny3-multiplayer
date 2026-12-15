using UnityEngine;

public class Eyes_Grandpa : MonoBehaviour
{
    public Camera CameraView;
    public float ViewRange = 100f;
    public GameObject Player;
    public bool IsChasing;
    public bool Seeing;
    public float TimerStopVision;
    public float MaxVisionConvinced = 4f;
    public AudioSource Talk;
    public AudioClip[] YappingClips;
    public float SquareMagnitude;
    public PlayerStatus PlayerStatus;
    public AI_Grandpa AI;
    public bool PlayerSpotted;
    public GameObject NoiseObjGranny;
    public AudioSource SeeS;
    public Escapes E;
    public float OriginalGrandpaPitch = 1f;
    public DoorLogic prisonerDoor;

    private void FixedUpdate()
    {
        if (Paused.IsPaused) return;
        if (Player == null || AI == null || PlayerStatus == null)
        {
            Seeing = false;
            return;
        }

        if (PlayerStatus.Killed)
        {
            Seeing = false;
            return;
        }

        Eyes_Granny.DifficultyVision(PlayerStatus, ref ViewRange, ref MaxVisionConvinced);

        if (Talk != null)
        {
            if (!AI.IsDying)
            {
                Talk.pitch = OriginalGrandpaPitch;
                Talk.volume = .25f;
            }
            else
            {
                if (Talk.pitch > 0f) Talk.pitch -= Time.deltaTime * .2f;
                else if (Talk.pitch < 0f) Talk.pitch = 0f;
                Talk.volume -= Time.deltaTime * .25f;
            }
        }

        Vector3 playerPos = Player.transform.position;
        Vector3 toPlayer = playerPos - transform.position;
        SquareMagnitude = toPlayer.sqrMagnitude;

        bool inView = CameraView != null
            ? Eyes_Granny.InView(CameraView, playerPos)
            : toPlayer.magnitude <= Mathf.Sqrt(Mathf.Max(1f, ViewRange)) &&
              Vector3.Angle(transform.forward, toPlayer.normalized) <= 68f;

        bool blocked = false;
        if (Physics.Linecast(transform.position, playerPos, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
            blocked = !hit.collider.CompareTag("Player");
        else
            blocked = true;

        if (blocked || (prisonerDoor != null && prisonerDoor.Locked) || AI.dizzy)
            Seeing = false;
        else if (SquareMagnitude < ViewRange && inView)
        {
            AI.IsChasing = true;
            if (!IsChasing)
            {
                if (!AI.IsDying && Talk != null && YappingClips != null && YappingClips.Length > 0)
                {
                    int clip = Random.Range(0, YappingClips.Length);
                    SoundTrigger.SpawnNoise(NoiseObjGranny, AI.transform.position, AI.transform.rotation);
                    AudioClip yap = YappingClips[clip];
                    if (yap != null) Talk.PlayOneShot(yap);
                }
                AI.ChaseAction();
                if ((!AI.gameObject.activeSelf || AI.Ally == null || !AI.Ally.IsChasing) && SeeS != null)
                    SeeS.Play();
                if (E != null) E.SeenOnce = true;
            }
            IsChasing = true;
            Seeing = true;
            PlayerSpotted = true;
            AI.UnSeenPlayer = false;
            TimerStopVision = 0f;
            if (AI.ScreenEffects != null) AI.ScreenEffects.NormalSee = true;
        }

        if (AI.IsChasing && !AI.IsAngry)
        {
            if (!Seeing)
            {
                TimerStopVision += Time.fixedDeltaTime;
                if (TimerStopVision < MaxVisionConvinced) return;

                TimerStopVision = 0f;
                AI.UnSeenPlayer = true;
                AI.StopChase();
                IsChasing = false;
                PlayerSpotted = false;
                if (AI.ScreenEffects != null)
                {
                    bool allyChasing = AI.Ally != null && AI.Ally.EnemyVision != null && AI.Ally.EnemyVision.IsChasing;
                    AI.ScreenEffects.NormalSee = allyChasing;
                }
            }
            else
            {
                AI.UnSeenPlayer = false;
                TimerStopVision = 0f;
            }
        }
    }
}
