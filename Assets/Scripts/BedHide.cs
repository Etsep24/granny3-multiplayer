using UnityEngine;
using Granny3OSP.UI;

public class BedHide : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public float Bed = 1f;
    public bool InBed;
    public bool NearBed;
    public Sprite InSprite;
    public Sprite OutSprite;
    public AudioSource Audio;
    public AudioClip GetIn;
    public AudioClip GetOut;
    public Transform PlayerNewPos;
    public GameObject Player;
    public GameObject OriginalCam;
    public GameObject CamInside;
    public GameObject CamHand;
    public float TimerAgain;
    public float MaxAgain = 0.6f;
    public FollowHand Handheld;
    public PickRay RayP;
    public PlayerStatus StatusPL;
    public Eyes_Granny GrannyEye;
    public Eyes_Grandpa GrandpaEye;
    public AI_Slendrina AISlendrina;

    private bool IsSofa => Mathf.RoundToInt(Bed) == 3;

    private void Update()
    {
        if (TimerAgain > 0f)
            TimerAgain -= Time.deltaTime;

        if (Paused.IsPaused) return;
        if (PlayerStatus != null && (PlayerStatus.Killed || PlayerStatus.IsJumpscared)) return;

        KeyCode interactKey = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
        if ((NearBed || InBed) && TimerAgain <= 0f && Input.GetKeyDown(interactKey))
        {
            ToggleBed();
        }
    }

    public void ToggleBed()
    {
        if (TimerAgain > 0f) return;
        TimerAgain = MaxAgain > 0f ? MaxAgain : 0.6f;

        if (!InBed)
            EnterBed();
        else
            ExitBed();
    }

    private void EnterBed()
    {
        InBed = true;
        SetBedFlags(true);

        if (Audio != null && GetIn != null) Audio.PlayOneShot(GetIn);
        if (OriginalCam != null) OriginalCam.SetActive(false);
        if (CamInside != null) CamInside.SetActive(true);
        if (Player != null)
        {
            var cc = Player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            var fps = Player.GetComponent<MobileFPS>();
            if (fps != null) { fps.AbleToMove = false; fps.isAllowedToMove = false; }
        }
        GameHUDController.Instance?.SetBedButton(true, IsSofa, ToggleBed);
    }

    private void ExitBed()
    {
        InBed = false;
        SetBedFlags(false);

        if (Audio != null && GetOut != null) Audio.PlayOneShot(GetOut);
        if (CamInside != null) CamInside.SetActive(false);
        if (OriginalCam != null) OriginalCam.SetActive(true);

        if (Player != null)
        {
            if (PlayerNewPos != null)
            {
                Player.transform.position = PlayerNewPos.position;
                Player.transform.rotation = PlayerNewPos.rotation;
            }
            var cc = Player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = true;
            var fps = Player.GetComponent<MobileFPS>();
            if (fps != null) { fps.AbleToMove = true; fps.isAllowedToMove = true; fps.CamK = true; }
        }
        GameHUDController.Instance?.SetBedButton(NearBed, IsSofa, ToggleBed);
    }

    public void ForceExitBed()
    {
        if (!InBed) return;
        ExitBed();
    }

    private void SetBedFlags(bool state)
    {
        var ps = PlayerStatus != null ? PlayerStatus : StatusPL;
        if (ps == null) return;
        int b = Mathf.RoundToInt(Bed);
        if (b == 1) ps.InBed1 = state;
        else if (b == 2) ps.InBed2 = state;
        else if (b == 3) ps.InBed3 = state;
        ps.HidingFromHouseEnemy = state;
        ps.HidingUnderThings = state;
    }

    public void DisableDeath()
    {
        ForceExitBed();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        NearBed = true;
        GameHUDController.Instance?.SetBedButton(true, IsSofa, ToggleBed);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        NearBed = false;
        if (!InBed)
            GameHUDController.Instance?.SetBedButton(false, IsSofa, null);
    }
}
