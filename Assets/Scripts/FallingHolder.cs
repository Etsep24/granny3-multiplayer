using System.Collections;
using UnityEngine;

public class FallingHolder : MonoBehaviour
{
    [Header("Core")]
    public CharacterController ch;
    public MobileFPS FPS;
    public PlayerStatus PlayerStatus;
    public PickRay Ray1;
    public DoorRay Ray2;
    public FootStep fsPlayer;

    [Header("Animations")]
    public Animation playerAnimation;
    public AnimationClip LandBad;

    [Header("Fall Settings")]
    public float FallDurationHold = 0.8f;
    public float FallChecker = 0.25f;
    public float FallMega = 1.6f;
    public float MinLethalFallHeight = 4.5f;
    public float Speed = 1f;

    [Header("Ground Checking")]
    public float groundCheckDis = 0.4f;
    public LayerMask groundLayer;

    [Header("Audio")]
    public GameObject LandSound;
    public GameObject LandSoundGrass;
    public AudioSource Falling;
    public AudioSource LandTiny;

    [Header("Fall Values")]
    public bool CanFallSound = true;
    public bool isFalling;
    public bool isLanding;
    public bool Fell;
    public bool Damaged;
    public bool DeathFall;
    public float fallDuration;
    public float DurateCan;

    [Header("Camera Stuff")]
    public Transform Cam;
    public bool CanCamSmooth;
    public Transform CamPivot;

    private bool _wasGrounded = true;
    private float _fallPeakY;

    private void Start()
    {
        _fallPeakY = transform.position.y;
    }

    private void Update()
    {
        if (ch == null || !ch.enabled || Paused.IsPaused) return;
        if (PlayerStatus != null && (PlayerStatus.Killed || PlayerStatus.IsJumpscared || PlayerStatus.HidingFromHouseEnemy))
        {
            ResetFallState();
            return;
        }
        if (FPS != null && (!FPS.AbleToMove || !FPS.isAllowedToMove))
        {
            ResetFallState();
            return;
        }

        bool grounded = ch.isGrounded || (FPS != null && FPS.InElev) || IsCloseToGround();
        if (!grounded)
        {
            if (_wasGrounded)
                _fallPeakY = transform.position.y;
            else if (transform.position.y > _fallPeakY)
                _fallPeakY = transform.position.y;

            fallDuration += Time.deltaTime;
            if (fallDuration >= FallChecker)
                isFalling = true;

            if (fallDuration >= FallDurationHold && CanFallSound && Falling != null && !Falling.isPlaying && (_fallPeakY - transform.position.y) >= 2.2f)
                Falling.Play();
        }
        else if (!_wasGrounded && isFalling)
        {
            if (Falling != null && Falling.isPlaying) Falling.Stop();
            float dropHeight = _fallPeakY - transform.position.y;
            bool lethal = fallDuration >= FallMega && dropHeight >= MinLethalFallHeight;
            HandleLanding(lethal);
            fallDuration = 0f;
            isFalling = false;
            _fallPeakY = transform.position.y;
        }
        else if (grounded)
        {
            fallDuration = 0f;
            isFalling = false;
            _fallPeakY = transform.position.y;
        }

        _wasGrounded = grounded;
    }

    private void ResetFallState()
    {
        fallDuration = 0f;
        isFalling = false;
        _wasGrounded = true;
        _fallPeakY = transform.position.y;
        if (Falling != null && Falling.isPlaying) Falling.Stop();
    }

    private bool IsCloseToGround()
    {
        if (ch == null) return false;
        float radius = Mathf.Clamp(ch.radius * 0.85f, 0.12f, 0.35f);
        Vector3 sphereOrigin = transform.position + ch.center - Vector3.up * Mathf.Max(0f, ch.height * 0.5f - radius);
        float castDist = Mathf.Max(0.45f, groundCheckDis);
        const int solidGroundMask = ~((1 << 2) | (1 << 7) | (1 << 13));
        return Physics.SphereCast(sphereOrigin, radius, Vector3.down, out _, castDist, solidGroundMask, QueryTriggerInteraction.Ignore);
    }

    public void HandleLanding(bool hit)
    {
        if (hit && PlayerStatus != null)
        {
            DeathFall = true;
            if (fsPlayer != null && fsPlayer.Outside && LandSoundGrass != null)
                Instantiate(LandSoundGrass, transform.position, Quaternion.identity);
            else if (LandSound != null)
                Instantiate(LandSound, transform.position, Quaternion.identity);

            if (playerAnimation != null && LandBad != null)
                playerAnimation.Play(LandBad.name);

            PlayerStatus.NormalDeath(false);
        }
        else
        {
            if (LandTiny != null) LandTiny.Play();
        }
    }

    private IEnumerator WaitForAnimationEnd(string animName)
    {
        isLanding = true;
        yield return new WaitForSeconds(0.5f);
        isLanding = false;
    }

    public void TestStop()
    {
        fallDuration = 0f;
        isFalling = false;
        DeathFall = false;
    }
}
