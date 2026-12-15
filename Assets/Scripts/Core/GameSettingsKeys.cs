using UnityEngine;

/// <summary>
/// Centralized PlayerPrefs keys and shared runtime settings helpers for Granny 3 OSP.
/// </summary>
public static class GameSettingsKeys
{
    public const string GameTitle = "Granny 3 Evolved";
    public const string DeveloperName = "OmGi";

    // General & Gameplay Options
    public const string Difficulty = "Diff";                  // 0=Easy, 1=Normal, 2=Hard, 3=Extreme, 4=Impossible
    public const string GameVersion = "CURVERSION";           // 0=1.0, 1=1.1, 2=1.2
    public const string Preset = "Preset";                    // 0..7 (In order, 1..6, Random)
    public const string PresetChooser = "PresetChoosin";      // Resolved preset 1..6 for current run
    public const string GrannyEnabled = "Granny";             // 1=On, 0=Off
    public const string GrandpaEnabled = "Grandpa";           // 1=On, 0=Off
    public const string SlendrinaEnabled = "Slendrina";       // 1=On, 0=Off
    public const string GrannyWeapon = "GrannyWP";            // 0=Bat, 1=Slingshot
    public const string NightmareMode = "Nightmare";          // 1=On, 0=Off
    public const string ExtrasEnabled = "Extras";             // 1=On, 0=Off
    public const string SeedSystemEnabled = "SeedSystem";     // 1=On, 0=Off
    public const string GameSeed = "GameSeed";                // int seed
    public const string RandomSeed = "RandomSeed";            // 1=Random, 0=Custom
    public const string MusicEnabled = "Music";               // 1=On, 0=Off
    public const string SmoothMovement = "SmoothM";           // 1=Smooth, 0=Snappy
    public const string LimpingEnabled = "Limping";           // 1=On, 0=Off
    public const string Volume = "Volume";                    // 0..1
    public const string Sensitivity = "sensitivity";          // 0.1..8

    // Visuals & URP Post-Processing Options
    public const string VSync = "Vsync";                      // 1=On, 0=Off
    public const string Quality = "Quality";                  // 0=Low, 1=Medium, 2=High, 3=Ultra
    public const string FOV = "FOV";                          // 0..7 index (60..95) or float FOV
    public const string Outlines = "Outlines";                // 0..10
    public const string FogEnabled = "FogEnabled";            // 1=On, 0=Off
    public const string OcclusionCulling = "Occlusion";       // 1=On, 0=Off
    public const string RealtimeLights = "RealtimeLights";    // 1=On, 0=Off
    public const string EffectAmbientOcclusion = "EFFECT_AMB";
    public const string EffectChase = "EFFECT_CC";
    public const string EffectColorGrading = "EFFECT_CG";
    public const string EffectDepthOfField = "EFFECT_DOF";
    public const string EffectMotionBlur = "EFFECT_MB";
    public const string EffectBloom = "EFFECT_BLOOM";

    // Economy & Shop Unlocks
    public const string Coins = "Coins";
    public const string UnlockGrannyWP = "GrannyWPUNLOCKED";
    public const string UnlockExtras = "EXTRASBOUGHT";
    public const string UnlockSeedSystem = "SEEDBOUGHT";
    public const string UnlockNightmare = "NMUNLOCKED";
    public const string UnlockImpossible = "IM_BOUGHT";
    public const string UnlockVersionControl = "VerControlUNLOCKED";

    // Slingshot Skins
    public const string SkinDefaultOn = "Slingshot_DefaultON";
    public const string SkinLavaOn = "Slingshot_LavaON";
    public const string SkinIceOn = "Slingshot_IceON";
    public const string SkinMagentaOn = "Slingshot_MagentaON";
    public const string SkinLavaFragments = "Slingshot_Lava_Fragments";
    public const string SkinIceFragments = "Slingshot_Ice_Fragments";
    public const string SkinMagentaFragments = "Slingshot_Magenta_Fragments";
    public const string ActiveSkin = "Slingshot_ActiveSkin";

    // Keybinds
    public const string PrimaryKey = "PrimaryInt_KEY";
    public const string SecondaryKey = "SecondaryInt_KEY";
    public const string DropKey = "Dropping_KEY";
    public const string CrouchKey = "Crouch_KEY";
    public const string WeaponKey = "WP_KEY";

    public static bool GetBool(string key, bool defaultValue = false)
    {
        return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
    }

    public static void SetBool(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
    }

    public static float GetFovDegrees()
    {
        // Menu FOV slider stores 0..7 -> 60, 65, 70, 75, 80, 85, 90, 95 (default 60 or 65)
        float raw = PlayerPrefs.GetFloat(FOV, 1f);
        if (raw >= 40f) return Mathf.Clamp(raw, 55f, 110f);
        return Mathf.Clamp(60f + Mathf.Round(raw) * 5f, 60f, 95f);
    }

    public static KeyCode GetKeyCode(string key, KeyCode fallback)
    {
        int code = PlayerPrefs.GetInt(key, (int)fallback);
        return System.Enum.IsDefined(typeof(KeyCode), code) ? (KeyCode)code : fallback;
    }
}
