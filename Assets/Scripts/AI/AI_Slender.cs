using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class AI_Slender : MonoBehaviour
{
    [Header("Main Components")]
    public Transform SlenderTransform;
    public Renderer SlenderMesh;
    public Camera CameraPlayer;
    public PlayerStatus PS;
    public float NearDis = 5f;
    public float FarDis = 18f;

    [Header("Positioning")]
    public Vector3 StartPosV;
    public Transform StartPos;
    public Transform LookAtPoint;
    public Transform stareHead;
    public Transform LookRayCast;
    public Transform[] locationsTeleport;
    public GameObject CamPivot;
    public Transform PlayerTransform;
    public MobileFPS FPS;
    public Transform HeadPL;

    [Header("Values")]
    public float Health = 100f;
    public float DamageSpeed = 22f;
    public bool PlayerCaughtAttention;
    public bool IsRenderingSlender;
    public bool SlenderTouchesPlayer;
    public LayerMask LayersRay;
    public float TimerTeleport;
    public float TimerMaxTeleport = 12f;
    public float TimerIdle;
    public float TimerMaxIdle = 20f;
    public bool canAttack = true;
    public bool PathingToPlayer;
    public float lookAtSpeed = 8f;

    [Header("Audio")]
    public AudioSource SawSource;
    public AudioSource SlenderHunts;
    public AudioClip StareFar;
    public AudioClip StareNear;
    public float CloseDistance = 7f;
    public float TeleportAwayDistance = 2.5f;

    [Header("UI")]
    public float BorderBloodValue;
    public float SpeedBorderFade = 0.5f;
    public float SpeedLookingFade = 1.2f;
    public float SpeedBorderFadeGo = 0.35f;
    public float SpeedLookingFadeGo = 0.8f;

    [Header("Others")]
    public EnemyController EC;
    public FallingHolder Fall;
    public BGManager BGM;

    private bool _stareCoroutineActive;
    private float _lookAwayTimer;
    private float _caughtDistance;

    private void Start()
    {
        if (StartPos != null)
            StartPosV = StartPos.position;
        else
            StartPosV = transform.position;

        Health = 100f;
        BorderBloodValue = 0f;
    }

    private void Update()
    {
        if (Paused.IsPaused) return;

        if (!GameSettingsKeys.GetBool(GameSettingsKeys.SlendrinaEnabled, true))
        {
            if (SlenderTransform != null && StartPos != null)
                SlenderTransform.position = StartPos.position;
            return;
        }

        if (PS != null && (PS.Killed || PS.IsJumpscared || PS.HidingFromHouseEnemy))
        {
            DisappearLogic();
            return;
        }

        if (PlayerTransform == null || CameraPlayer == null || SlenderMesh == null) return;

        float dist = Vector3.Distance(transform.position, PlayerTransform.position);
        bool visible = CameraRenderSlendrina(SlenderMesh, CameraPlayer);
        bool clearSight = false;

        if (visible && LookRayCast != null && HeadPL != null)
        {
            Vector3 dir = HeadPL.position - LookRayCast.position;
            if (!Physics.Raycast(LookRayCast.position, dir.normalized, out RaycastHit hit, dir.magnitude, LayersRay) ||
                hit.transform == PlayerTransform || hit.transform.IsChildOf(PlayerTransform))
            {
                clearSight = true;
            }
        }

        IsRenderingSlender = visible && clearSight && dist <= FarDis;

        // Rotate towards player
        Vector3 lookDir = PlayerTransform.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 6f);

        if (IsRenderingSlender)
        {
            if (!PlayerCaughtAttention)
            {
                PlayerCaughtAttention = true;
                _caughtDistance = dist;
            }
            _lookAwayTimer = 0f;

            if (dist >= _caughtDistance + 3.0f || dist > CloseDistance + 3.0f)
            {
                DisappearLogic();
                return;
            }

            float dmgFactor = dist <= CloseDistance ? DamageSpeed * 1.5f : DamageSpeed;
            Health -= Time.deltaTime * dmgFactor;
            BorderBloodValue = Mathf.MoveTowards(BorderBloodValue, 1f, Time.deltaTime * SpeedLookingFade);

            if (SawSource != null && !SawSource.isPlaying)
            {
                SawSource.clip = dist <= CloseDistance ? StareNear : StareFar;
                if (SawSource.clip != null) SawSource.Play();
            }

            if (dist <= TeleportAwayDistance && TeleportAwayDistance > 0f)
            {
                DisappearLogic();
                return;
            }

            if (Health <= 0f && canAttack && PS != null && DamageSpeed > 0f)
            {
                if (SlenderHunts != null) SlenderHunts.Play();
                PS.NormalDeath(false);
            }
        }
        else
        {
            if (SawSource != null && SawSource.isPlaying) SawSource.Stop();
            Health = Mathf.MoveTowards(Health, 100f, Time.deltaTime * 25f);
            BorderBloodValue = Mathf.MoveTowards(BorderBloodValue, 0f, Time.deltaTime * Mathf.Max(SpeedBorderFadeGo, 1.2f));

            if (PlayerCaughtAttention)
            {
                _lookAwayTimer += Time.deltaTime;
                if (_lookAwayTimer >= 0.25f || dist >= _caughtDistance + 2.5f)
                {
                    DisappearLogic();
                    return;
                }
            }
            else
            {
                TimerTeleport += Time.deltaTime;
                if (TimerTeleport >= TimerMaxTeleport)
                {
                    TimerTeleport = 0f;
                    Teleport();
                }
            }
        }

        GameHUDController.Instance?.SetSlendrinaBloodAlpha(BorderBloodValue);

        if (BorderBloodValue > 0.25f && !_stareCoroutineActive)
            StartCoroutine(screenDistort());
    }

    private bool CameraRenderSlendrina(Renderer MeshE, Camera Player)
    {
        if (MeshE == null || Player == null) return false;
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Player);
        return GeometryUtility.TestPlanesAABB(planes, MeshE.bounds);
    }

    public void EnemySpawn()
    {
        Health = 100f;
        canAttack = true;
        Teleport();
    }

    public void ReturnIdle()
    {
        DisappearLogic();
    }

    public void DisappearLogic()
    {
        PlayerCaughtAttention = false;
        IsRenderingSlender = false;
        _lookAwayTimer = 0f;
        TimerTeleport = 0f;
        BorderBloodValue = 0f;
        Health = 100f;
        if (SawSource != null && SawSource.isPlaying) SawSource.Stop();
        GameHUDController.Instance?.SetSlendrinaBloodAlpha(0f);
        if (StartPos != null)
            transform.position = StartPos.position;
        else
            transform.position = StartPosV;
    }

    public void Teleport()
    {
        if (locationsTeleport == null || locationsTeleport.Length == 0) return;
        int idx = Random.Range(0, locationsTeleport.Length);
        if (locationsTeleport[idx] != null)
        {
            transform.position = locationsTeleport[idx].position;
            transform.rotation = locationsTeleport[idx].rotation;
        }
        Health = 100f;
        TimerTeleport = 0f;
    }

    private IEnumerator screenDistort()
    {
        _stareCoroutineActive = true;
        while (IsRenderingSlender && BorderBloodValue > 0.1f)
        {
            if (stareHead != null && CamPivot != null)
            {
                Vector3 dir = stareHead.position - CamPivot.transform.position;
                if (dir.sqrMagnitude > 0.001f)
                {
                    Quaternion target = Quaternion.LookRotation(dir);
                    CamPivot.transform.rotation = Quaternion.Slerp(CamPivot.transform.rotation, target, Time.deltaTime * lookAtSpeed * 0.2f);
                }
            }
            yield return null;
        }
        _stareCoroutineActive = false;
    }
}
