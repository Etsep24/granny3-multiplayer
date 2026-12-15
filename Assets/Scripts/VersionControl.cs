using UnityEngine;

public class VersionControl : MonoBehaviour
{
    public GameObject wallsOneOne;
    public EnemyController EC;
    public AI_Granny AI;
    public AI_Grandpa AI2;

    [Header("Object Management 1.0-1.1")]
    public GameObject[] DisableOneOneObjects;
    public GameObject[] DisableOneZeroObjects;
    public ItemPresetSetup fuse_Setup;
    public ItemPresetSetup cable_Setup;
    public ItemPresetSetup crank_Setup;
    public ItemPresetSetup coconut_Setup;
    public ItemPresetSetup plank_Setup;
    public ItemPresetSetup wpKey_Setup;
    public ItemPresetSetup shedKey_Setup;
    public ItemPresetSetup firewood_Setup;
    public ItemPresetSetup trainKey_Setup;
    public ItemPresetSetup teddy_Setup;
    public ItemPresetSetup safeKey_Setup;
    public ItemPresetSetup matches_Setup;
    public ItemPresetSetup pdKey_Setup;

    public Transform fusePreset1_First;
    public Transform cablePreset1_First;
    public Transform crankPreset1_First;
    public Transform coconutPreset1_First;
    public Transform plankPreset1_First;
    public Transform wpKeyPreset1_First;
    public Transform shedKeyPreset2_First;
    public Transform cablePreset2_First;
    public Transform trainKeyPreset2_Second;
    public Transform firewoodPreset2_First;
    public Transform wpKeyPreset2_First;
    public Transform shedKeyPreset3_First;
    public Transform crankPreset3_First;
    public Transform trainKeyPreset3_Second;
    public Transform wpKeyPreset3_First;
    public Transform shedKeyPreset4_First;
    public Transform teddyPreset4_First;
    public Transform safeKeyPreset4_First;
    public Transform wpKeyPreset4_First;
    public Transform crankPreset5_First;
    public Transform matchesPreset5_First;
    public Transform pdKeyPreset5_First;
    public Transform coconutPreset5_First;
    public Transform wpKeyPreset5_First;
    public Transform safeKeyPreset5_First;
    public Transform fusePreset6_First;
    public Transform pdKeyPreset6_First;
    public Transform coconutPreset6_First;
    public Transform wpKeyPreset6_First;
    public Transform teddyPreset6_First;
    public HandleObjects HO;

    private void Awake()
    {
        ApplyVersion();
    }

    public void ApplyVersion()
    {
        bool verUnlocked = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockVersionControl, false);
        int ver = verUnlocked ? Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.GameVersion, 2), 0, 2) : 2;
        // 0 = 1.0, 1 = 1.1, 2 = 1.2
        // CellarWallPiece (V1.0) seals the cellar subway tunnel in v1.0 ONLY
        if (wallsOneOne != null) wallsOneOne.SetActive(ver == 0);

        if (DisableOneZeroObjects != null)
        {
            foreach (var obj in DisableOneZeroObjects)
                if (obj != null) obj.SetActive(ver != 0);
        }
        if (DisableOneOneObjects != null)
        {
            foreach (var obj in DisableOneOneObjects)
                if (obj != null) obj.SetActive(ver >= 2);
        }

        if (ver < 2)
        {
            OverridePreset(fuse_Setup, 1, fusePreset1_First);
            OverridePreset(cable_Setup, 1, cablePreset1_First);
            OverridePreset(crank_Setup, 1, crankPreset1_First);
            OverridePreset(coconut_Setup, 1, coconutPreset1_First);
            OverridePreset(plank_Setup, 1, plankPreset1_First);
            OverridePreset(wpKey_Setup, 1, wpKeyPreset1_First);

            OverridePreset(shedKey_Setup, 2, shedKeyPreset2_First);
            OverridePreset(cable_Setup, 2, cablePreset2_First);
            OverridePreset(trainKey_Setup, 2, trainKeyPreset2_Second);
            OverridePreset(firewood_Setup, 2, firewoodPreset2_First);
            OverridePreset(wpKey_Setup, 2, wpKeyPreset2_First);

            OverridePreset(shedKey_Setup, 3, shedKeyPreset3_First);
            OverridePreset(crank_Setup, 3, crankPreset3_First);
            OverridePreset(trainKey_Setup, 3, trainKeyPreset3_Second);
            OverridePreset(wpKey_Setup, 3, wpKeyPreset3_First);

            OverridePreset(shedKey_Setup, 4, shedKeyPreset4_First);
            OverridePreset(teddy_Setup, 4, teddyPreset4_First);
            OverridePreset(safeKey_Setup, 4, safeKeyPreset4_First);
            OverridePreset(wpKey_Setup, 4, wpKeyPreset4_First);

            OverridePreset(crank_Setup, 5, crankPreset5_First);
            OverridePreset(matches_Setup, 5, matchesPreset5_First);
            OverridePreset(pdKey_Setup, 5, pdKeyPreset5_First);
            OverridePreset(coconut_Setup, 5, coconutPreset5_First);
            OverridePreset(wpKey_Setup, 5, wpKeyPreset5_First);
            OverridePreset(safeKey_Setup, 5, safeKeyPreset5_First);

            OverridePreset(fuse_Setup, 6, fusePreset6_First);
            OverridePreset(pdKey_Setup, 6, pdKeyPreset6_First);
            OverridePreset(coconut_Setup, 6, coconutPreset6_First);
            OverridePreset(wpKey_Setup, 6, wpKeyPreset6_First);
            OverridePreset(teddy_Setup, 6, teddyPreset6_First);
        }
    }

    private static void OverridePreset(ItemPresetSetup setup, int presetIndex, Transform target)
    {
        if (setup == null || target == null) return;
        switch (presetIndex)
        {
            case 1: setup.PositionMain_P1 = target; break;
            case 2: setup.PositionMain_P2 = target; break;
            case 3: setup.PositionMain_P3 = target; break;
            case 4: setup.PositionMain_P4 = target; break;
            case 5: setup.PositionMain_P5 = target; break;
            case 6: setup.PositionMain_P6 = target; break;
        }
    }
}
