using UnityEngine;

public class CrouchHolder : MonoBehaviour
{
    [Header("Core")]
    public CharacterController controller;
    public MobileFPS FPS2;
    public FallingHolder HolderF;
    public FootStep StepsHold;
    public Days days;
    public KeyCode CrouchKey = KeyCode.C;
    public Transform checkGround;

    [Header("Animations")]
    public Animation Cam;
    public Animation Anim;

    [Header("Audio")]
    public AudioClip C;
    public AudioClip S;
    public AudioSource Hold;

    [Header("Crouch/Stand State")]
    public bool On1;
    public bool On2;
    public bool isCrouching;
    public bool IsCrouched;
    public bool Starter;
    public bool Disabled;

    [Header("Above Obstacle Check")]
    public Transform UpCheck;
    public float RadiusSphere = 0.15f;
    public float RadiusSphere2 = 0.05f;
    public float RadiusSphere3 = 2f;
    public bool IsBelow;
    public LayerMask MasksCrouch;

    [Header("Character Controller (Unused)")]
    public Vector3 originalCenter;
    public float originalHeight;
    public Vector3 originalPosition;

    private PlayerCrouch _modularCrouch;

    private void Start()
    {
        _modularCrouch = GetComponent<PlayerCrouch>();
        if (_modularCrouch == null)
        {
            _modularCrouch = gameObject.AddComponent<PlayerCrouch>();
            _modularCrouch.Initialize(this, FPS2);
        }
    }

    private void Update()
    {
        if (_modularCrouch != null)
        {
            _modularCrouch.Disabled = Disabled;
            IsCrouched = _modularCrouch.IsCrouched;
            isCrouching = IsCrouched;
        }
    }

    public bool CanStandUp()
    {
        return _modularCrouch == null || _modularCrouch.CanStandUp();
    }

    public void WhichFloor(bool outside, bool house, bool water)
    {
        if (StepsHold == null) return;
        StepsHold.Outside = outside;
        StepsHold.House = house;
        StepsHold.Water = water;
    }

    public void StartCrouch()
    {
        _modularCrouch?.StartCrouch();
    }

    public void StopCrouch()
    {
        _modularCrouch?.StopCrouch();
    }

    public void CrouchStopJumpscare()
    {
        _modularCrouch?.ForceStandForJumpscare();
        IsCrouched = false;
        isCrouching = false;
    }
}
