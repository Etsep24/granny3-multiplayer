using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class LockPickRay : MonoBehaviour
{
    public GameObject lockPickAvailable;
    public Animation doorLockPicking;
    public float distanceRay = 3f;
    public float lockPickProgress;
    public string nameCollHitLockPick;
    public DoorLogic currentDoor;
    public bool availableToLockPick;
    public bool lockPicking;
    public GameObject lockPickingSound;
    public PickRay PRay;
    public GameObject Player;
    public PlayerStatus PS;
    public AudioClip lockPickedSound;
    public GameObject lockPickHintKeybind;
    public GameObject indicatorKeyLockPick;
    public bool lockPickActivated;
    public bool hasLockpick;

    private KeyCode _interactKey = KeyCode.E;

    private void Start()
    {
        _interactKey = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
        GameHUDController.Instance?.SetLockpickPresence(hasLockpick);
        GameHUDController.Instance?.SetLockpickActiveUI(false, 0f);
    }

    public void GrantLockpick()
    {
        hasLockpick = true;
        GameHUDController.Instance?.SetLockpickPresence(true);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        if (PS != null && (PS.Killed || PS.IsJumpscared)) return;

        _interactKey = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
        float dist = distanceRay > 0f ? distanceRay : 3.5f;

        currentDoor = null;
        availableToLockPick = false;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, dist))
        {
            bool isLockpickColl = hit.collider.gameObject.name == nameCollHitLockPick ||
                                  hit.collider.gameObject.name.IndexOf("LockPick", System.StringComparison.OrdinalIgnoreCase) >= 0;
            var dl = hit.collider.GetComponent<DoorLogic>() ?? hit.collider.GetComponentInParent<DoorLogic>();
            if (dl != null && dl.Locked && (dl.LockpickAvailable || isLockpickColl))
            {
                currentDoor = dl;
                availableToLockPick = true;
            }
        }

        GameHUDController.Instance?.SetLockpickPresence(hasLockpick);

        if (availableToLockPick && !hasLockpick)
        {
            GameHUDController.Instance?.SetLockpickActiveUI(false, 0f);
            if (Input.GetKeyDown(_interactKey))
                PRay?.TimedTextInitiate("I need a lockpick");
            return;
        }

        if (availableToLockPick && hasLockpick && Input.GetKey(_interactKey))
        {
            lockPicking = true;
            if (lockPickingSound != null && !lockPickingSound.activeSelf) lockPickingSound.SetActive(true);
            float speed = currentDoor.lockPickSpeed > 0f ? currentDoor.lockPickSpeed : 0.45f;
            if (currentDoor.lockPickHighSpedUp) speed *= 1.6f;

            lockPickProgress = Mathf.MoveTowards(lockPickProgress, 1f, Time.deltaTime * speed);
            GameHUDController.Instance?.SetLockpickActiveUI(true, lockPickProgress);

            if (!lockPickActivated)
            {
                lockPickActivated = true;
                StartCoroutine(HowtoUseLockPick());
            }

            if (lockPickProgress >= 1f)
            {
                lockPickProgress = 0f;
                lockPicking = false;
                if (lockPickingSound != null) lockPickingSound.SetActive(false);
                if (lockPickedSound != null) AudioSource.PlayClipAtPoint(lockPickedSound, transform.position);
                currentDoor.UnlockDoor(true);
                GameHUDController.Instance?.SetLockpickActiveUI(false, 0f);
            }
        }
        else
        {
            if (lockPicking)
            {
                lockPicking = false;
                if (lockPickingSound != null) lockPickingSound.SetActive(false);
            }
            lockPickProgress = Mathf.MoveTowards(lockPickProgress, 0f, Time.deltaTime * 0.8f);
            GameHUDController.Instance?.SetLockpickActiveUI(availableToLockPick && hasLockpick, lockPickProgress);
        }
    }

    private IEnumerator HowtoUseLockPick()
    {
        if (lockPickHintKeybind != null) lockPickHintKeybind.SetActive(true);
        yield return new WaitForSeconds(3f);
        if (lockPickHintKeybind != null) lockPickHintKeybind.SetActive(false);
    }
}
