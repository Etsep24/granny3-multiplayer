using System;
using System.Collections.Generic;
using UnityEngine;
using Granny3OSP.UI;

public class KeyBindManage : MonoBehaviour
{
    [Header("KeyCodes Interactions")]
    public GameObject PrimaryB;
    public GameObject SecondaryB;
    public GameObject DropB;
    public GameObject CrouchB;
    public GameObject ShootB;

    [Header("Key Codes")]
    public KeyCode PrimaryInteraction = KeyCode.E;
    public KeyCode SecondaryInteraction = KeyCode.F;
    public KeyCode Dropping = KeyCode.Space;
    public KeyCode Crouching = KeyCode.C;
    public KeyCode Shooting = KeyCode.Mouse0;

    [Header("Variables")]
    public float CurrentKeyBindTab;
    public List<KeyCode> allowedKeys = new List<KeyCode>();
    public bool WaitingForKey;
    public KeyCode NewKey;

    [Header("Others")]
    public GameObject KeyBindMenu;
    public GameObject PressEnterText;

    [Header("Scripts")]
    public PickRay PickRay;
    public DoorRay DoorRay;
    public CrouchHolder CrouchHolder;
    public RayRemoveTraps BearRay;

    private static readonly string[] TabTitles =
    {
        "Primary Interaction",
        "Secondary Interaction",
        "Dropping",
        "Crouch  Standing",
        "Weapon Usage"
    };

    private void Start()
    {
        LoadKeyBinds();
        ApplyToGameplayScripts();
        if (GameHUDController.Instance != null)
        {
            GameHUDController.Instance.KeyBindRef = this;
            RefreshUI();
        }
    }

    private void Update()
    {
        if (!WaitingForKey) return;

        if (NewKey != KeyCode.None && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
        {
            ConfirmNewKey();
            return;
        }

        DetectKeyPress();
    }

    private void LoadKeyBinds()
    {
        PrimaryInteraction = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
        SecondaryInteraction = GameSettingsKeys.GetKeyCode(GameSettingsKeys.SecondaryKey, KeyCode.F);
        Dropping = GameSettingsKeys.GetKeyCode(GameSettingsKeys.DropKey, KeyCode.Space);
        Crouching = GameSettingsKeys.GetKeyCode(GameSettingsKeys.CrouchKey, KeyCode.C);
        Shooting = GameSettingsKeys.GetKeyCode(GameSettingsKeys.WeaponKey, KeyCode.Mouse0);
    }

    private void ApplyToGameplayScripts()
    {
        if (PickRay != null)
        {
            PickRay.MainInteract = PrimaryInteraction;
            PickRay.DropKey = Dropping;
            PickRay.ShootKey = Shooting;
        }
        if (DoorRay != null)
            DoorRay.InteractKey = PrimaryInteraction;
        if (CrouchHolder != null)
            CrouchHolder.CrouchKey = Crouching;
        if (BearRay != null)
            BearRay.KeyInteract = SecondaryInteraction;
    }

    public void StartCurrentTabRebind()
    {
        StartRebind(Mathf.RoundToInt(CurrentKeyBindTab));
    }

    public void StartRebind(int i)
    {
        CurrentKeyBindTab = Mathf.Clamp(i, 0, 4);
        WaitingForKey = true;
        NewKey = KeyCode.None;
        RefreshUI();
    }

    public void DetectKeyPress()
    {
        foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
        {
            if (k == KeyCode.None || k == KeyCode.Escape || k == KeyCode.Return || k == KeyCode.KeypadEnter)
                continue;
            if (Input.GetKeyDown(k))
            {
                NewKey = k;
                RefreshUI();
                break;
            }
        }
    }

    public void ConfirmNewKey()
    {
        if (NewKey == KeyCode.None) return;
        int tab = Mathf.RoundToInt(CurrentKeyBindTab);
        switch (tab)
        {
            case 0:
                PrimaryInteraction = NewKey;
                PlayerPrefs.SetInt(GameSettingsKeys.PrimaryKey, (int)NewKey);
                break;
            case 1:
                SecondaryInteraction = NewKey;
                PlayerPrefs.SetInt(GameSettingsKeys.SecondaryKey, (int)NewKey);
                break;
            case 2:
                Dropping = NewKey;
                PlayerPrefs.SetInt(GameSettingsKeys.DropKey, (int)NewKey);
                break;
            case 3:
                Crouching = NewKey;
                PlayerPrefs.SetInt(GameSettingsKeys.CrouchKey, (int)NewKey);
                break;
            case 4:
                Shooting = NewKey;
                PlayerPrefs.SetInt(GameSettingsKeys.WeaponKey, (int)NewKey);
                break;
        }
        PlayerPrefs.Save();
        WaitingForKey = false;
        NewKey = KeyCode.None;
        ApplyToGameplayScripts();
        RefreshUI();
    }

    public void BackOrNextTab(int i)
    {
        WaitingForKey = false;
        NewKey = KeyCode.None;
        int next = Mathf.RoundToInt(CurrentKeyBindTab) + i;
        if (next < 0) next = 4;
        if (next > 4) next = 0;
        CurrentKeyBindTab = next;
        RefreshUI();
    }

    public void RefreshUI()
    {
        int tab = Mathf.Clamp(Mathf.RoundToInt(CurrentKeyBindTab), 0, 4);
        KeyCode current = tab switch
        {
            0 => PrimaryInteraction,
            1 => SecondaryInteraction,
            2 => Dropping,
            3 => Crouching,
            _ => Shooting
        };
        string keyText = WaitingForKey
            ? (NewKey == KeyCode.None ? "..." : FormatKey(NewKey))
            : FormatKey(current);

        GameHUDController.Instance?.UpdateKeybindUI(TabTitles[tab], keyText, WaitingForKey && NewKey != KeyCode.None);
    }

    public static string FormatKey(KeyCode k)
    {
        return k switch
        {
            KeyCode.Mouse0 => "LMB",
            KeyCode.Mouse1 => "RMB",
            KeyCode.Mouse2 => "MMB",
            _ => k.ToString()
        };
    }
}
