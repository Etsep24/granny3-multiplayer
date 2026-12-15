using UnityEngine;

public class ItemPresetSetup : MonoBehaviour
{
    public HandleObjects OM;
    public Transform NewPosition;
    public bool WorldLocal;

    [Header("Preset 1 Manage")]
    public Transform PositionMain_P1;
    public Transform PositionExtra_P1;

    [Header("Preset 2 Manage")]
    public Transform PositionMain_P2;
    public Transform PositionExtra_P2;

    [Header("Preset 3 Manage")]
    public Transform PositionMain_P3;
    public Transform PositionExtra_P3;

    [Header("Preset 4 Manage")]
    public Transform PositionMain_P4;
    public Transform PositionExtra_P4;

    [Header("Preset 5 Manage")]
    public Transform PositionMain_P5;
    public Transform PositionExtra_P5;

    [Header("Preset 6 Manage")]
    public Transform PositionMain_P6;
    public Transform PositionExtra_P6;

    private void Start()
    {
        if (GameSettingsKeys.GetBool(GameSettingsKeys.UnlockSeedSystem, false) &&
            GameSettingsKeys.GetBool(GameSettingsKeys.SeedSystemEnabled, false))
            return;

        int preset = OM != null ? Mathf.Clamp(Mathf.RoundToInt(OM.PresetChoosenCurrent), 1, 6)
                                : Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.PresetChooser, 1), 1, 6);
        bool extras = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockExtras, false) &&
                      GameSettingsKeys.GetBool(GameSettingsKeys.ExtrasEnabled, false);

        Transform target = preset switch
        {
            1 => extras && PositionExtra_P1 != null ? PositionExtra_P1 : PositionMain_P1,
            2 => extras && PositionExtra_P2 != null ? PositionExtra_P2 : PositionMain_P2,
            3 => extras && PositionExtra_P3 != null ? PositionExtra_P3 : PositionMain_P3,
            4 => extras && PositionExtra_P4 != null ? PositionExtra_P4 : PositionMain_P4,
            5 => extras && PositionExtra_P5 != null ? PositionExtra_P5 : PositionMain_P5,
            _ => extras && PositionExtra_P6 != null ? PositionExtra_P6 : PositionMain_P6,
        };

        if (target == null) target = NewPosition;
        if (target == null) return;

        if (WorldLocal)
        {
            transform.localPosition = target.localPosition;
            transform.localRotation = target.localRotation;
        }
        else
        {
            transform.position = target.position;
            transform.rotation = target.rotation;
        }

        if (TryGetComponent<Rigidbody>(out var rb) && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
