using UnityEngine;

public class Eyes_Granny : MonoBehaviour
{
    public Camera CameraView;
    public float ViewRange = 100f;
    public GameObject Player;
    public bool IsChasing;
    public bool Seeing;
    public float TimerStopVision;
    public float MaxVisionConvinced = 4f;
    public float SquareMagnitude;
    public PlayerStatus PlayerStatus;
    public AI_Granny AI;
    public bool PlayerSpotted;
    public AudioSource SeeS;
    public Escapes E;
    public DoorLogic prisonerDoor;

    public static void DifficultyVision(PlayerStatus status, ref float viewRange, ref float maxConvinced)
    {
        bool under = status != null && status.HidingUnderThings;
        switch (DifficultyLevel.Rules)
        {
            case 0: viewRange = 500f; maxConvinced = under ? 3f : 6f; break;
            case 1: viewRange = 900f; maxConvinced = under ? 4f : 8f; break;
            case 2: viewRange = 1200f; maxConvinced = under ? 5f : 10f; break;
            case 3: viewRange = 1500f; maxConvinced = under ? 5.5f : 12f; break;
            case 4: viewRange = 1500f; maxConvinced = under ? 6f : 16f; break;
        }
    }

    public static bool InView(Camera cam, Vector3 player)
    {
        if (cam == null) return false;
        Vector3 v = cam.WorldToViewportPoint(player);
        return v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f;
    }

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

        DifficultyVision(PlayerStatus, ref ViewRange, ref MaxVisionConvinced);

        Vector3 playerPos = Player.transform.position;
        Vector3 toPlayer = playerPos - transform.position;
        SquareMagnitude = toPlayer.sqrMagnitude;

        bool inView = CameraView != null
            ? InView(CameraView, playerPos)
            : toPlayer.magnitude <= Mathf.Sqrt(Mathf.Max(1f, ViewRange)) &&
              Vector3.Angle(transform.forward, toPlayer.normalized) <= 65f;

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
                AI.IsFollowingSound = false;
                AI.IsWalking = false;
                AI.IsIdle = false;
                AI.IsSearching = false;
                AI.TimerChoosing = 0f;
                AI.SearchTimer = 0f;
                AI.TimerBedCaught = 0f;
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
