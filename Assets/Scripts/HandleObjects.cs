using UnityEngine;
using Granny3OSP.UI;

public class HandleObjects : MonoBehaviour
{
    public GameObject MainItems;
    public GameObject AmmoThere;
    public GameObject sling;
    public GameObject baton;
    public float PresetChoosenCurrent;
    public GameObject Seed_Main;
    public GameObject Seed_Extra;
    public GameObject Seed_11;
    public GameObject Seed_10;
    public GameObject SeedStuff;
    public GameObject[] ExtrasItems;
    public GameObject ExtrasPlace;
    public GameObject[] disabledForExtras;
    public GameObject submarine;
    public Transform teleportSubmarinePoint;
    public GameObject facilityRobot;
    public GameObject triggerEatRegister;
    public GameObject[] registerButtons;
    public Transform barrierFruity;

    private void Awake()
    {
        int presetPref = Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Preset, 0), 0, 7);
        int chosen;
        if (presetPref == 0)
        {
            int next = PlayerPrefs.GetInt(GameSettingsKeys.PresetChooser, 0) + 1;
            if (next < 1 || next > 6) next = 1;
            PlayerPrefs.SetInt(GameSettingsKeys.PresetChooser, next);
            chosen = next;
        }
        else if (presetPref >= 1 && presetPref <= 6)
        {
            chosen = presetPref;
            PlayerPrefs.SetInt(GameSettingsKeys.PresetChooser, chosen);
        }
        else
        {
            chosen = Random.Range(1, 7);
            PlayerPrefs.SetInt(GameSettingsKeys.PresetChooser, chosen);
        }
        PresetChoosenCurrent = chosen;
        PlayerPrefs.Save();

        bool extras = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockExtras, false) &&
                      GameSettingsKeys.GetBool(GameSettingsKeys.ExtrasEnabled, false);
        bool grannySling = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockGrannyWP, false) &&
                           GameSettingsKeys.GetBool(GameSettingsKeys.GrannyWeapon, false);

        if (MainItems != null) MainItems.SetActive(true);
        if (sling != null) sling.SetActive(!grannySling);
        if (baton != null) baton.SetActive(grannySling);

        if (ExtrasPlace != null) ExtrasPlace.SetActive(extras);
        if (ExtrasItems != null)
        {
            foreach (var obj in ExtrasItems)
                if (obj != null) obj.SetActive(extras);
        }
        if (disabledForExtras != null)
        {
            foreach (var obj in disabledForExtras)
                if (obj != null) obj.SetActive(!extras);
        }
        if (facilityRobot != null) facilityRobot.SetActive(extras);
        if (triggerEatRegister != null) triggerEatRegister.SetActive(extras);
        if (registerButtons != null)
        {
            foreach (var btn in registerButtons)
                if (btn != null) btn.SetActive(extras);
        }
        if (submarine != null)
        {
            submarine.SetActive(extras);
            if (extras && teleportSubmarinePoint != null)
            {
                submarine.transform.position = teleportSubmarinePoint.position;
                submarine.transform.rotation = teleportSubmarinePoint.rotation;
            }
        }

        bool useSeed = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockSeedSystem, false) &&
                       GameSettingsKeys.GetBool(GameSettingsKeys.SeedSystemEnabled, false);
        bool verUnlocked = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockVersionControl, false);
        int ver = verUnlocked ? Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.GameVersion, 2), 0, 2) : 2;

        if (SeedStuff != null) SeedStuff.SetActive(useSeed);
        if (Seed_Main != null) Seed_Main.SetActive(useSeed && ver == 2 && !extras);
        if (Seed_Extra != null) Seed_Extra.SetActive(useSeed && extras);
        if (Seed_11 != null) Seed_11.SetActive(useSeed && ver == 1 && !extras);
        if (Seed_10 != null) Seed_10.SetActive(useSeed && ver == 0 && !extras);

        int diff = DifficultyLevel.Current;
        if (AmmoThere != null) AmmoThere.SetActive(diff < 3); // Extreme/Impossible limit extra ammo
        GameHUDController.Instance?.RefreshGameInfoStats();
    }
}
