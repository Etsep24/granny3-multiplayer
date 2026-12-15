using UnityEngine;

/// <summary>
/// Modular player interaction coordinator: dispatches primary/secondary/drop/weapon input
/// across pickups, doors, lockpicking, beartrap removal, hiding, and puzzles, and reports
/// unified HUD prompt state to UI Toolkit.
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    public static PlayerInteraction Instance { get; private set; }

    [Header("Subsystem References")]
    public PickRay pickRay;
    public DoorRay doorRay;
    public LockPickRay lockPickRay;
    public RayRemoveTraps trapRay;
    public PlayerStatus playerStatus;
    public Inventory inventory;
    public KeyBindManage keyBindManage;

    public KeyCode PrimaryKey => GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
    public KeyCode SecondaryKey => GameSettingsKeys.GetKeyCode(GameSettingsKeys.SecondaryKey, KeyCode.F);
    public KeyCode DropKey => GameSettingsKeys.GetKeyCode(GameSettingsKeys.DropKey, KeyCode.Space);
    public KeyCode WeaponKey => GameSettingsKeys.GetKeyCode(GameSettingsKeys.WeaponKey, KeyCode.Mouse0);

    public bool IsHoveringItem { get; set; }
    public bool IsHoveringDoorOrInteractable { get; set; }
    public bool IsHoveringClimb { get; set; }
    public string ActiveItemHighlight { get; set; }
    public string ActiveNeedHint { get; set; }

    private void Awake()
    {
        Instance = this;
    }

    public void Initialize(PlayerStatus status)
    {
        playerStatus = status;
        if (pickRay == null) pickRay = GetComponentInChildren<PickRay>(true);
        if (doorRay == null) doorRay = GetComponentInChildren<DoorRay>(true);
        if (lockPickRay == null) lockPickRay = GetComponentInChildren<LockPickRay>(true);
        if (trapRay == null) trapRay = GetComponentInChildren<RayRemoveTraps>(true);
        if (inventory == null) inventory = Object.FindFirstObjectByType<Inventory>();
        if (keyBindManage == null) keyBindManage = Object.FindFirstObjectByType<KeyBindManage>();
    }

    public bool CanInteract()
    {
        if (Paused.IsPaused) return false;
        if (playerStatus != null && (playerStatus.Killed || playerStatus.IsJumpscared)) return false;
        if (playerStatus != null && playerStatus.Days != null && playerStatus.Days.WakingUp) return false;
        return true;
    }
}
