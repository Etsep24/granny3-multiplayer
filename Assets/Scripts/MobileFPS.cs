using System.Collections;
using UnityEngine;

public class MobileFPS : MonoBehaviour
{
    [Header("Core")]
    public Transform playerCamera;
    public CharacterController characterController;
    public Camera playerCamera2;
    public Transform CamPivot;

    [Header("Movement Related")]
    public float moveSpeed = 6f;
    public float SpeedMove = 6f;
    public float SpeedMoveCrouch = 3.6f;
    public float FallSpeed = 26f;
    public bool isMoving;

    [Header("Camera Rotate")]
    public float cameraRotationSpeed = 4f;
    public float maxXRotation = 85f;
    public float minXRotation = -85f;
    public Animation CameraAnim;
    public bool RotateXReser;
    public float rotationX;
    public float SpeedFade = 1.5f;

    [Header("Player Status")]
    public bool IsCrouched;
    public bool isAllowedToMove;
    public bool AbleToMove;
    public bool CanFade;
    public bool CamK = true;
    public bool InWeb;
    public GameObject momHand;

    [Header("Ground Checking")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayerMask;

    [Header("Other Components")]
    public FallingHolder FallingHolder;
    public PlayerStatus PS;
    public Days SystemDay;

    [Header("Platform Related")]
    public GameObject PlayerStuff;
    public bool InElev;
    public float ElevatorYAxis;
    public Vector3 LastElevPos;
    public GameObject ElevatorObj;
    public bool WasOnPlatform;

    private PlayerLook _playerLook;
    private PlayerMovement _playerMovement;
    private PlayerCrouch _playerCrouch;
    private PlayerInteraction _playerInteraction;

    private void Awake()
    {
        if (characterController == null) characterController = GetComponent<CharacterController>();
        EnsureModularPlayerComponents();
    }

    private void Start()
    {
        EnsureModularPlayerComponents();
        AdjustSpeed(PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2f));
    }

    public void EnsureModularPlayerComponents()
    {
        if (_playerLook == null)
        {
            _playerLook = GetComponent<PlayerLook>();
            if (_playerLook == null) _playerLook = gameObject.AddComponent<PlayerLook>();
            _playerLook.Initialize(this);
        }

        if (_playerCrouch == null)
        {
            _playerCrouch = GetComponent<PlayerCrouch>();
            if (_playerCrouch == null) _playerCrouch = gameObject.AddComponent<PlayerCrouch>();
            _playerCrouch.Initialize(GetComponent<CrouchHolder>(), this);
        }

        if (_playerMovement == null)
        {
            _playerMovement = GetComponent<PlayerMovement>();
            if (_playerMovement == null) _playerMovement = gameObject.AddComponent<PlayerMovement>();
            _playerMovement.Initialize(this, _playerCrouch);
        }

        if (_playerInteraction == null)
        {
            _playerInteraction = GetComponent<PlayerInteraction>();
            if (_playerInteraction == null) _playerInteraction = gameObject.AddComponent<PlayerInteraction>();
            _playerInteraction.Initialize(PS);
        }
    }

    public void ApplyFinalMovements()
    {
        isAllowedToMove = true;
        AbleToMove = true;
    }

    public void HandleVerticalMovement() { }

    public void AdjustSpeed(float newSpeed)
    {
        cameraRotationSpeed = newSpeed;
        if (_playerLook != null) _playerLook.SetSensitivity(newSpeed);
    }

    public void ReserRotation()
    {
        rotationX = 0f;
        _playerLook?.ResetLook();
    }

    public void DragHead(float timerToBack)
    {
        _playerLook?.DragHead(timerToBack);
    }

    public void ForcefulCameraAvailability()
    {
        CamK = true;
        AbleToMove = true;
        isAllowedToMove = true;
        if (playerCamera2 != null) playerCamera2.enabled = true;
    }

    public void ResetRotationSlendrina()
    {
        _playerLook?.ResetLook();
    }

    public void ResetRotation()
    {
        rotationX = 0f;
        _playerLook?.ResetLook();
    }

    public void OnControllerColliderHit(ControllerColliderHit OBJ)
    {
        if (OBJ == null || OBJ.collider == null) return;
        if (OBJ.collider.CompareTag("Noice") || OBJ.collider.CompareTag("noiseobject"))
        {
            var st = OBJ.collider.GetComponent<SoundTrigger>();
            st?.PlayRandomSound();
        }
    }
}
