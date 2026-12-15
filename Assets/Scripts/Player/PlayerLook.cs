using System.Collections;
using UnityEngine;

/// <summary>
/// Modular first-person camera look, FOV management, cursor lock, and forced jumpscare look-at controller.
/// </summary>
public class PlayerLook : MonoBehaviour
{
    [Header("References")]
    public Transform yawTarget;
    public Transform pitchPivot;
    public Camera playerCamera;
    public PlayerStatus playerStatus;
    public MobileFPS legacyFps;

    [Header("Look Settings")]
    public float sensitivity = 2.0f;
    public float minPitch = -85f;
    public float maxPitch = 85f;

    [Header("FOV Settings")]
    public float baseFov = 65f;
    public float chaseFovDelta = 6f;
    public float fovLerpSpeed = 5f;

    private float _pitch;
    private float _dragRestoreTimer;
    private Transform _forcedLookTarget;
    private float _forcedLookSpeed = 10f;
    private Coroutine _dragCoroutine;

    public float CurrentPitch => _pitch;

    public void Initialize(MobileFPS fps)
    {
        legacyFps = fps;
        if (fps != null)
        {
            yawTarget = fps.transform;
            pitchPivot = fps.CamPivot != null ? fps.CamPivot : fps.playerCamera;
            playerCamera = fps.playerCamera2;
            playerStatus = fps.PS;
            minPitch = fps.minXRotation != 0f ? fps.minXRotation : -85f;
            maxPitch = fps.maxXRotation != 0f ? fps.maxXRotation : 85f;
            baseFov = GameSettingsKeys.GetFovDegrees();
            if (playerCamera != null)
                playerCamera.fieldOfView = baseFov;
        }
        sensitivity = PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2.0f);
    }

    private void Awake()
    {
        if (yawTarget == null) yawTarget = transform;
        sensitivity = PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2.0f);
        baseFov = GameSettingsKeys.GetFovDegrees();
    }

    private void Update()
    {
        if (Paused.IsPaused)
        {
            UpdateCursorState(false);
            return;
        }

        if (playerStatus != null && (playerStatus.Killed || playerStatus.IsJumpscared))
        {
            HandleForcedLook();
            UpdateCursorState(false);
            return;
        }

        bool canLook = IsLookAllowed();
        UpdateCursorState(!canLook ? false : true);

        if (canLook && _forcedLookTarget == null && _dragRestoreTimer <= 0f)
        {
            float sens = PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, sensitivity);
            float mouseX = Input.GetAxis("Mouse X") * sens;
            float mouseY = Input.GetAxis("Mouse Y") * sens;

            if (yawTarget != null)
                yawTarget.Rotate(Vector3.up * mouseX);

            _pitch = Mathf.Clamp(_pitch - mouseY, minPitch, maxPitch);
            if (pitchPivot != null)
                pitchPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
        else if (_forcedLookTarget != null)
        {
            HandleForcedLook();
        }

        UpdateFov();
    }

    private bool IsLookAllowed()
    {
        if (legacyFps != null)
        {
            if (!legacyFps.AbleToMove || !legacyFps.CamK)
                return false;
            if (legacyFps.SystemDay != null && legacyFps.SystemDay.WakingUp)
                return false;
        }
        if (playerStatus != null && (playerStatus.InBed1 || playerStatus.InBed2 || playerStatus.InBed3))
            return false;
        return true;
    }

    private void HandleForcedLook()
    {
        Transform target = _forcedLookTarget;
        if (target == null && playerStatus != null)
        {
            if (playerStatus.LookAtGranny && playerStatus.GrannyPLook != null)
                target = playerStatus.GrannyPLook.transform;
            else if (playerStatus.LookAtGrandpa && playerStatus.GrandpaPLook != null)
                target = playerStatus.GrandpaPLook.transform;
            else if (playerStatus.lookAtAlligator && playerStatus.alligatorPLook != null)
                target = playerStatus.alligatorPLook;
        }

        if (target == null || pitchPivot == null) return;

        float spd = playerStatus != null && playerStatus.LookSpeed > 0f ? playerStatus.LookSpeed : _forcedLookSpeed;
        Vector3 dir = target.position - pitchPivot.position;
        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            pitchPivot.rotation = Quaternion.Slerp(pitchPivot.rotation, targetRot, Time.deltaTime * spd);
        }
    }

    private void UpdateFov()
    {
        if (playerCamera == null) return;
        float targetFov = baseFov;
        if (playerStatus != null && playerStatus.ScreenEffects != null && playerStatus.ScreenEffects.NormalSee)
            targetFov = baseFov + chaseFovDelta;

        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFov, Time.deltaTime * fovLerpSpeed);
    }

    public void SetSensitivity(float newSensitivity)
    {
        sensitivity = Mathf.Clamp(newSensitivity, 0.1f, 10f);
        if (legacyFps != null)
            legacyFps.cameraRotationSpeed = sensitivity;
    }

    public void ResetLook()
    {
        _pitch = 0f;
        _forcedLookTarget = null;
        if (pitchPivot != null)
            pitchPivot.localRotation = Quaternion.identity;
        if (playerCamera != null)
            playerCamera.fieldOfView = baseFov;
    }

    public void DragHead(float duration, Transform target = null)
    {
        if (_dragCoroutine != null)
            StopCoroutine(_dragCoroutine);
        _dragCoroutine = StartCoroutine(DragHeadRoutine(duration, target));
    }

    private IEnumerator DragHeadRoutine(float duration, Transform target)
    {
        _dragRestoreTimer = duration;
        _forcedLookTarget = target;
        yield return new WaitForSeconds(duration);
        _dragRestoreTimer = 0f;
        _forcedLookTarget = null;
        _dragCoroutine = null;
    }

    private void UpdateCursorState(bool locked)
    {
        bool shouldLock = locked && Cursor.lockState != CursorLockMode.Locked;
        bool shouldUnlock = !locked && Cursor.lockState != CursorLockMode.None;
        if (shouldLock)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else if (shouldUnlock)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
