using UnityEngine;
using Granny3OSP.UI;

public class DoorRay : MonoBehaviour
{
    [Header("Main Components")]
    public float RaycastDis = 3.2f;
    public GameObject Ring;
    public bool buttonClicked;
    public GameObject Player;
    public PickRay PickRay;
    public PlayerStatus PlayerStatus;
    public HandleObjects OM;
    public KeyCode InteractKey = KeyCode.E;
    public ScreenEffects ScreenEffects;
    public WindowJumping WJ;

    [Header("Noisy Points Related")]
    public GameObject NoiseGranny;
    public GameObject NoiseGrandpa;
    public Transform ToiletNoiseSpawn;
    public Transform PianoNoiseSpawn;

    [Header("Highlights")]
    public GameObject firstHotAirPart1Highlight;
    public GameObject firstHotAirPart2Highlight;
    public GameObject firstHotAirPart3Highlight;
    public GameObject propaneTankHighlight;
    public GameObject gasValveHighlight;

    [Header("Sound effects")]
    public AudioSource Audio;

    [Header("Others")]
    public BGManager BG;
    public EscapeRouteChecks ERC;
    public CrowChimney CC;
    public GuillotineAnim GA;
    public Days dayStuff;

    private DoorLogic _hoveredDoor;
    private Animated _hoveredAnimated;
    private bool _hoveringDoor;

    private void Start()
    {
        InteractKey = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        if (PlayerStatus != null && (PlayerStatus.Killed || PlayerStatus.IsJumpscared)) return;
        if (dayStuff != null && dayStuff.WakingUp) return;

        InteractKey = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
        float dist = RaycastDis > 0f ? RaycastDis : 3.2f;

        _hoveredDoor = null;
        _hoveredAnimated = null;
        _hoveringDoor = false;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, dist))
        {
            _hoveredDoor = hit.collider.GetComponent<DoorLogic>() ?? hit.collider.GetComponentInParent<DoorLogic>();
            if (_hoveredDoor != null)
            {
                _hoveringDoor = true;
            }
            else
            {
                _hoveredAnimated = hit.collider.GetComponent<Animated>() ?? hit.collider.GetComponentInParent<Animated>();
                if (_hoveredAnimated != null)
                    _hoveringDoor = true;
            }

            if (Input.GetKeyDown(InteractKey) || buttonClicked)
            {
                buttonClicked = false;
                if (_hoveredDoor != null)
                {
                    _hoveredDoor.OpeningClosingAttempts();
                }
                else if (_hoveredAnimated != null)
                {
                    _hoveredAnimated.OpeningClosingAttempts();
                }
                else
                {
                    var bh = hit.collider.GetComponent<BedHide>() ?? hit.collider.GetComponentInParent<BedHide>();
                    bh?.ToggleBed();
                    var wj = hit.collider.GetComponent<WindowJumping>() ?? hit.collider.GetComponentInParent<WindowJumping>();
                    wj?.JumpInside();
                }
            }
        }

        if (PlayerInteraction.Instance != null)
            PlayerInteraction.Instance.IsHoveringDoorOrInteractable = _hoveringDoor;
    }

    private void HandleButtonClick()
    {
        buttonClicked = true;
    }
}
