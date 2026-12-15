using UnityEngine;

/// <summary>
/// Modular crouch/stand controller managing CharacterController height, ceiling obstacle checks,
/// camera pivot lowering, and crouch/stand audio.
/// </summary>
public class PlayerCrouch : MonoBehaviour
{
    [Header("References")]
    public CharacterController controller;
    public Transform cameraPivot;
    public Transform upCheck;
    public CrouchHolder legacyCrouch;
    public MobileFPS legacyFps;

    [Header("Dimensions")]
    public float standHeight = 1.8f;
    public float crouchHeight = 0.95f;
    public float standPivotY = 0.65f;
    public float crouchPivotY = 0.1f;
    public float transitionSpeed = 6.0f;

    [Header("Ceiling Check")]
    public float upCheckRadius = 0.25f;
    public LayerMask obstacleMask = ~0;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip crouchClip;
    public AudioClip standClip;

    public bool IsCrouched { get; private set; }
    public bool Disabled { get; set; }

    private Vector3 _standCenter;
    private bool _capturedDimensions;
    private bool _capturedPivot;

    public void Initialize(CrouchHolder crouchHolder, MobileFPS fps)
    {
        legacyCrouch = crouchHolder;
        legacyFps = fps;
        if (crouchHolder != null)
        {
            controller = crouchHolder.controller != null ? crouchHolder.controller : GetComponent<CharacterController>();
            upCheck = crouchHolder.UpCheck;
            upCheckRadius = crouchHolder.RadiusSphere > 0f ? crouchHolder.RadiusSphere : 0.25f;
            if (crouchHolder.MasksCrouch.value != 0)
                obstacleMask = crouchHolder.MasksCrouch;
            audioSource = crouchHolder.Hold;
            crouchClip = crouchHolder.C;
            standClip = crouchHolder.S;
        }
        if (fps != null)
        {
            if (controller == null) controller = fps.characterController;
            cameraPivot = fps.CamPivot != null ? fps.CamPivot : fps.playerCamera;
        }
        CaptureStandingDefaults();
    }

    private void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        CaptureStandingDefaults();
    }

    private void CaptureStandingDefaults()
    {
        if (!_capturedDimensions && controller != null && controller.height > 0.5f)
        {
            standHeight = controller.height;
            _standCenter = controller.center;
            crouchHeight = Mathf.Max(0.75f, standHeight * 0.52f);
            _capturedDimensions = true;
        }

        if (!_capturedPivot && _capturedDimensions && cameraPivot != null)
        {
            standPivotY = cameraPivot.localPosition.y;
            crouchPivotY = standPivotY - (standHeight - crouchHeight) * 0.8f;
            _capturedPivot = true;
        }
    }

    private void Update()
    {
        if (Paused.IsPaused || Disabled)
            return;

        if (legacyFps != null && (!legacyFps.isAllowedToMove || (legacyFps.SystemDay != null && legacyFps.SystemDay.WakingUp)))
            return;

        if (legacyFps != null && legacyFps.PS != null && (legacyFps.PS.Killed || legacyFps.PS.IsJumpscared))
            return;

        KeyCode key = GameSettingsKeys.GetKeyCode(GameSettingsKeys.CrouchKey,
            legacyCrouch != null && legacyCrouch.CrouchKey != KeyCode.None ? legacyCrouch.CrouchKey : KeyCode.C);

        if (Input.GetKeyDown(key))
        {
            if (!IsCrouched)
                StartCrouch();
            else if (CanStandUp())
                StopCrouch();
        }

        ApplyHeightAndPivotSmooth();
    }

    public bool CanStandUp()
    {
        if (upCheck == null)
            return true;

        return !Physics.CheckSphere(upCheck.position, upCheckRadius, obstacleMask, QueryTriggerInteraction.Ignore);
    }

    public void StartCrouch()
    {
        if (IsCrouched) return;
        IsCrouched = true;
        SyncLegacyFlags();
        PlayClip(crouchClip);
    }

    public void StopCrouch()
    {
        if (!IsCrouched || !CanStandUp()) return;
        IsCrouched = false;
        SyncLegacyFlags();
        PlayClip(standClip);
    }

    public void ForceStandForJumpscare()
    {
        IsCrouched = false;
        SyncLegacyFlags();
        if (controller != null)
        {
            controller.height = standHeight;
            controller.center = _standCenter;
        }
        if (cameraPivot != null)
        {
            Vector3 lp = cameraPivot.localPosition;
            lp.y = standPivotY;
            cameraPivot.localPosition = lp;
        }
    }

    private void ApplyHeightAndPivotSmooth()
    {
        float step = Mathf.Max(0.01f, transitionSpeed) * Time.deltaTime;

        float targetHeight = IsCrouched ? crouchHeight : standHeight;
        if (controller != null)
        {
            controller.height = Mathf.MoveTowards(controller.height, targetHeight, step);
            float heightDelta = standHeight - controller.height;
            controller.center = new Vector3(_standCenter.x, _standCenter.y - heightDelta * 0.5f, _standCenter.z);
        }

        if (cameraPivot != null)
        {
            float targetY = IsCrouched ? crouchPivotY : standPivotY;
            Vector3 lp = cameraPivot.localPosition;
            lp.y = Mathf.MoveTowards(lp.y, targetY, step);
            cameraPivot.localPosition = lp;
        }
    }

    private void SyncLegacyFlags()
    {
        if (legacyCrouch != null)
        {
            legacyCrouch.IsCrouched = IsCrouched;
            legacyCrouch.isCrouching = IsCrouched;
        }
        if (legacyFps != null)
            legacyFps.IsCrouched = IsCrouched;
    }

    private void PlayClip(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
