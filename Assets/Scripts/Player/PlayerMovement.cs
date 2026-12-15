using UnityEngine;

/// <summary>
/// Modular first-person CharacterController movement, smooth/snappy acceleration,
/// cobweb/crouch speed scaling, gravity, and moving platform (dumbwaiter) tracking.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("Core References")]
    public CharacterController controller;
    public MobileFPS legacyFps;
    public PlayerCrouch playerCrouch;
    public FootStep footStep;
    public FallingHolder fallingHolder;

    [Header("Movement Settings")]
    public float walkSpeed = 6.0f;
    public float crouchSpeed = 3.6f;
    public float webSpeedMultiplier = 0.45f;
    public float gravity = 26.0f;
    public float maxFallSpeed = 45.0f;
    public float smoothAccelRate = 12.0f;
    public float smoothDecelRate = 14.0f;

    [Header("Footsteps")]
    public float walkStepInterval = 0.46f;
    public float crouchStepInterval = 0.68f;

    [Header("Runtime State")]
    public bool isMoving;
    public bool isGrounded;

    private Vector3 _horizontalVelocity;
    private float _verticalVelocity;
    private float _stepTimer;
    private Transform _activePlatform;
    private Vector3 _lastPlatformPosition;
    private readonly RaycastHit[] _groundHits = new RaycastHit[8];

    public void Initialize(MobileFPS fps, PlayerCrouch crouch)
    {
        legacyFps = fps;
        playerCrouch = crouch;
        if (fps != null)
        {
            controller = fps.characterController;
            walkSpeed = fps.SpeedMove > 0f ? fps.SpeedMove : 6.0f;
            crouchSpeed = fps.SpeedMoveCrouch > 0f && fps.SpeedMoveCrouch < walkSpeed ? fps.SpeedMoveCrouch : walkSpeed * 0.6f;
            gravity = fps.FallSpeed > 0f ? fps.FallSpeed : 26.0f;
            fallingHolder = fps.FallingHolder;
            if (footStep == null)
                footStep = fps.GetComponentInChildren<FootStep>();
        }
    }

    private void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        if (footStep == null) footStep = GetComponentInChildren<FootStep>();
        if (fallingHolder == null) fallingHolder = GetComponent<FallingHolder>();
    }

    private void Update()
    {
        if (controller == null || !controller.enabled || Paused.IsPaused)
            return;

        if (legacyFps != null && legacyFps.PS != null && (legacyFps.PS.Killed || legacyFps.PS.IsJumpscared))
            return;

        ApplyPlatformDelta();

        isGrounded = CheckGrounded();
        bool allowed = CanMove();

        float targetSpeed = GetCurrentTargetSpeed();
        Vector3 inputDir = allowed ? ReadMoveInput() : Vector3.zero;
        Vector3 desiredHorizontal = inputDir * targetSpeed;

        bool smoothMovement = GameSettingsKeys.GetBool(GameSettingsKeys.SmoothMovement, true);
        if (smoothMovement)
        {
            float rate = inputDir.sqrMagnitude > 0.01f ? smoothAccelRate : smoothDecelRate;
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredHorizontal, rate * targetSpeed * Time.deltaTime);
        }
        else
        {
            _horizontalVelocity = desiredHorizontal;
        }

        if (isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;
        else
        {
            _verticalVelocity -= gravity * Time.deltaTime;
            _verticalVelocity = Mathf.Max(_verticalVelocity, -Mathf.Max(1f, maxFallSpeed));
        }

        Vector3 motion = _horizontalVelocity + Vector3.up * _verticalVelocity;
        controller.Move(motion * Time.deltaTime);

        isMoving = allowed && _horizontalVelocity.sqrMagnitude > 0.15f;
        if (legacyFps != null)
            legacyFps.isMoving = isMoving;

        UpdateFootsteps();
    }

    private bool CanMove()
    {
        if (legacyFps != null)
        {
            if (!legacyFps.isAllowedToMove || !legacyFps.AbleToMove)
                return false;
            if (legacyFps.SystemDay != null && legacyFps.SystemDay.WakingUp)
                return false;
            if (legacyFps.PS != null && (legacyFps.PS.InBed1 || legacyFps.PS.InBed2 || legacyFps.PS.InBed3))
                return false;
        }
        return true;
    }

    private float GetCurrentTargetSpeed()
    {
        bool crouched = (playerCrouch != null && playerCrouch.IsCrouched) || (legacyFps != null && legacyFps.IsCrouched);
        float spd = crouched ? crouchSpeed : walkSpeed;
        if (legacyFps != null && legacyFps.InWeb)
            spd *= webSpeedMultiplier;
        return spd;
    }

    private Vector3 ReadMoveInput()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = transform.right * h + transform.forward * v;
        if (dir.sqrMagnitude > 1f)
            dir.Normalize();
        return dir;
    }

    private bool CheckGrounded()
    {
        if (controller.isGrounded)
            return true;

        float radius = Mathf.Clamp(controller.radius * 0.9f, 0.08f, 0.45f);
        Vector3 feet = transform.position + controller.center - Vector3.up * Mathf.Max(0f, controller.height * 0.5f - radius);
        Vector3 origin = feet + Vector3.up * 0.03f;
        float castDistance = 0.15f;
        LayerMask mask = legacyFps != null && legacyFps.groundLayerMask.value != 0
            ? legacyFps.groundLayerMask
            : (LayerMask)~0;

        int hitCount = Physics.SphereCastNonAlloc(origin, radius, Vector3.down, _groundHits, castDistance, mask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = _groundHits[i].collider;
            if (hit == null) continue;
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            if (_groundHits[i].normal.y > 0.25f) return true;
        }
        return false;
    }

    private void ApplyPlatformDelta()
    {
        if (legacyFps != null && legacyFps.InElev && legacyFps.ElevatorObj != null)
        {
            Transform plat = legacyFps.ElevatorObj.transform;
            if (_activePlatform != plat)
            {
                _activePlatform = plat;
                _lastPlatformPosition = plat.position;
            }
            else
            {
                Vector3 delta = plat.position - _lastPlatformPosition;
                if (delta.sqrMagnitude > 0f)
                    controller.Move(delta);
                _lastPlatformPosition = plat.position;
            }
        }
        else
        {
            _activePlatform = null;
        }
    }

    private void UpdateFootsteps()
    {
        if (!isMoving || !isGrounded || footStep == null)
        {
            _stepTimer = 0.08f;
            return;
        }

        bool crouched = (playerCrouch != null && playerCrouch.IsCrouched) || (legacyFps != null && legacyFps.IsCrouched);
        float interval = crouched ? crouchStepInterval : walkStepInterval;
        _stepTimer -= Time.deltaTime;
        if (_stepTimer <= 0f)
        {
            footStep.PlaySound();
            _stepTimer = interval;
        }
    }

    public void ResetVelocity()
    {
        _horizontalVelocity = Vector3.zero;
        _verticalVelocity = 0f;
        isMoving = false;
    }
}
