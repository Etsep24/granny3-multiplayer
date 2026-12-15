using UnityEngine;
using Granny3OSP.UI;

public class RayRemoveTraps : MonoBehaviour
{
    public float RaycastDis = 3f;
    public GameObject TrapRemoval;
    public AudioClip KillTrap;
    public AudioClip KillTrapNM;
    public bool Trapped;
    public float ValueClock;
    public float SpeedRev = 0.5f;
    public ScreenEffects ScreenEffects;
    public GameObject Player;
    public PlayerStatus PlayerStatus;
    public LayerMask LS;
    public KeyCode KeyInteract = KeyCode.E;

    private BearTrapLogic _activeTrap;

    private void Start()
    {
        KeyInteract = GameSettingsKeys.GetKeyCode(GameSettingsKeys.SecondaryKey, KeyCode.F);
        GameHUDController.Instance?.SetBearTrapUI(false, 0f);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        KeyInteract = GameSettingsKeys.GetKeyCode(GameSettingsKeys.SecondaryKey, KeyCode.F);

        if (_activeTrap == null)
        {
            foreach (var t in Object.FindObjectsByType<BearTrapLogic>(FindObjectsSortMode.None))
            {
                if (t.TrappedPlayer)
                {
                    _activeTrap = t;
                    Trapped = true;
                    break;
                }
            }
        }

        if (_activeTrap == null || !_activeTrap.TrappedPlayer)
        {
            Trapped = false;
            ValueClock = 0f;
            GameHUDController.Instance?.SetBearTrapUI(false, 0f);
            return;
        }

        if (Input.GetKey(KeyInteract))
        {
            ValueClock = Mathf.MoveTowards(ValueClock, 1f, Time.deltaTime * (SpeedRev > 0f ? SpeedRev : 0.65f));
            GameHUDController.Instance?.SetBearTrapUI(true, ValueClock);
            if (ValueClock >= 1f)
            {
                ValueClock = 0f;
                Trapped = false;
                AudioClip clip = GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false) && KillTrapNM != null ? KillTrapNM : KillTrap;
                if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position);
                _activeTrap.ShootGun();
                _activeTrap = null;
                GameHUDController.Instance?.SetBearTrapUI(false, 0f);
            }
        }
        else
        {
            ValueClock = Mathf.MoveTowards(ValueClock, 0f, Time.deltaTime * 0.4f);
            GameHUDController.Instance?.SetBearTrapUI(true, ValueClock);
        }
    }
}
