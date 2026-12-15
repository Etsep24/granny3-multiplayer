using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Granny3OSP.Core;
using Granny3OSP.UI;

public class Escapes : MonoBehaviour
{
    public GameObject MobileFPS;
    public PickRay Ray;
    public GameObject SpaceT;
    public GameObject HandHold;
    public GameObject UIElem;
    public GameObject Texts;
    public BGManager BG;
    public Transform GameOverTurnOff;
    public GameObject GrannyS;
    public GameObject GrandpaS;
    public GameObject TheEndT;
    public ScreenEffects ScreenEffects;
    public EnemyController EC;
    public GameObject Granny;
    public GameObject Grandpa;
    public Paused PauseLogic;
    public GameObject BloodScreens;
    public GameObject UINew;
    public GameObject TimerUISwitch;
    public PlayerStatus PS;
    public bool DiedOnce;
    public bool UsedWPOnce;
    public bool SeenOnce;
    public AI_Alligator alligator;
    public TicketControlBot ticketBot;
    public EscapeTriggerGate ETG;
    public EscapeRouteChecks ERC;
    public GameObject slendrina;
    public CribTrigger cribTrigger;

    [Header("Gate Stuff")]
    public Transform PosGrannyEndGate;
    public Transform PosGrandpaEndGate;
    public Transform posSlendrinaGateEnd;
    public GameObject escapeGateMusic;
    public GameObject cutsceneGateCam;

    [Header("Train Stuff")]
    public Transform PosGrannyEndTrain;
    public Transform PosGrandpaEndTrain;
    public Transform posSlendrinaTrainEnd;
    public Animation trainAnim;
    public Animation acceleratorAnim;
    public GameObject cutsceneCamTrain;
    public GameObject cutsceneCamTrainEscaped;
    public GameObject escapeTrainMusic;

    [Header("Balloon Stuff")]
    public Transform PosGrannyEndBalloon;
    public Transform PosGrandpaEndBalloon;
    public Transform posSlendrinaBalloonEnd;
    public GameObject cutsceneCamBalloon;
    public GameObject escapeBalloonMusic;
    public GameObject playerSilhouette;
    public Transform hotAirContainer;
    public BalloonLogic BL;

    [Header("Submarine Stuff")]
    public Transform PosGrannyEndSubmarine;
    public Transform PosGrandpaEndSubmarine;
    public Transform posSlendrinaSubmarine;
    public GameObject cutsceneCamSubmarine;
    public GameObject escapeSubmarineMusic;
    public GameObject submarineObjectTop;
    public GameObject slideDoorBottom1;
    public GameObject slideDoorBottom2;
    public GameObject slenderEnemy;
    public Transform slenderEndPosition;
    public GameObject resetFloorStuff;
    public GameObject moonlightRLT;
    public GameObject soulHuntSFX;

    private bool _escaping;

    private void BeginEscapeSequence(string routeType)
    {
        if (_escaping) return;
        _escaping = true;

        if (PS != null) PS.TimerStopped = true;
        CutsceneUtility.DisablePlayerForCutscene(MobileFPS);
        Ray?.OffHoldingItemLogic();
        if (BG != null) { BG.CanFade = false; BG.GrannyHunting = false; }
        if (soulHuntSFX != null) soulHuntSFX.SetActive(false);

        GameHUDController.Instance?.SetMainHudVisible(false);
        GameHUDController.Instance?.SetBloodScreenAlpha(0f);
        GameHUDController.Instance?.SetSlendrinaBloodAlpha(0f);

        UnlockEscapeAchievements(routeType);
        EscapeCoinsEarn();
    }

    private void PositionEnemies(Transform gPos, Transform gpPos, Transform sPos)
    {
        GameObject gObj = Granny != null ? Granny : GrannyS;
        GameObject gpObj = Grandpa != null ? Grandpa : GrandpaS;
        CutsceneUtility.PlaceCutsceneCharacter(gObj, gPos, "Granny_Idle");
        CutsceneUtility.PlaceCutsceneCharacter(gpObj, gpPos, "Grandpa_Idle");
        CutsceneUtility.PlaceCutsceneCharacter(slendrina, sPos);
    }

    public void EscapeGate()
    {
        BeginEscapeSequence("Gate");
        CutsceneUtility.ActivateCutsceneRoot(cutsceneGateCam);
        if (escapeGateMusic != null) escapeGateMusic.SetActive(true);
        PositionEnemies(PosGrannyEndGate, PosGrandpaEndGate, posSlendrinaGateEnd);
        StartCoroutine(WaitGate());
    }

    public void EscapeTrain()
    {
        BeginEscapeSequence("Train");
        if (cutsceneCamTrainEscaped != null) cutsceneCamTrainEscaped.SetActive(false);
        CutsceneUtility.ActivateCutsceneRoot(cutsceneCamTrain);
        if (escapeTrainMusic != null) escapeTrainMusic.SetActive(true);
        CutsceneUtility.PlayAnimationClip(trainAnim);
        CutsceneUtility.PlayAnimationClip(acceleratorAnim);
        PositionEnemies(PosGrannyEndTrain, PosGrandpaEndTrain, posSlendrinaTrainEnd);
        StartCoroutine(WaitTrain());
    }

    public void EscapeBalloon()
    {
        BeginEscapeSequence("Balloon");
        CutsceneUtility.ActivateCutsceneRoot(cutsceneCamBalloon);
        if (BL != null)
        {
            var anim = BL.GetComponent<Animation>();
            if (anim != null && anim.GetClip("BalloonUp") != null)
                anim.Play("BalloonUp");
        }
        if (escapeBalloonMusic != null) escapeBalloonMusic.SetActive(true);
        if (playerSilhouette != null) playerSilhouette.SetActive(true);
        PositionEnemies(PosGrannyEndBalloon, PosGrandpaEndBalloon, posSlendrinaBalloonEnd);
        StartCoroutine(WaitBalloon());
    }

    public void EscapeSubmarine()
    {
        BeginEscapeSequence("Submarine");
        if (cutsceneCamSubmarine != null)
        {
            cutsceneCamSubmarine.SetActive(true);
            var subEvents = cutsceneCamSubmarine.GetComponentInChildren<SubmarineAnimationEvents>(true);
            if (subEvents != null)
            {
                if (subEvents.camSubmarine != null) subEvents.camSubmarine.SetActive(false);
                if (subEvents.camSubAccess != null) CutsceneUtility.ActivateCutsceneRoot(subEvents.camSubAccess);
            }
            CutsceneUtility.ActivateCutsceneRoot(cutsceneCamSubmarine);
            if (subEvents != null && subEvents.camSubmarine != null)
                subEvents.camSubmarine.SetActive(false);
        }
        if (escapeSubmarineMusic != null) escapeSubmarineMusic.SetActive(true);
        if (submarineObjectTop != null)
            CutsceneUtility.PlayAnimationClip(submarineObjectTop.GetComponent<Animation>());
        CutsceneUtility.PlaceCutsceneCharacter(slenderEnemy, slenderEndPosition);
        PositionEnemies(PosGrannyEndSubmarine, PosGrandpaEndSubmarine, posSlendrinaSubmarine);
        StartCoroutine(WaitSubmarine());
    }

    private IEnumerator WaitTrain()
    {
        yield return new WaitForSeconds(8.5f);
        if (cutsceneCamTrain != null) cutsceneCamTrain.SetActive(false);
        if (cutsceneCamTrainEscaped != null)
            CutsceneUtility.ActivateCutsceneRoot(cutsceneCamTrainEscaped, 12);
        yield return new WaitForSeconds(12.6f);
        yield return FinishEscapeToMenu();
    }

    private IEnumerator WaitGate()
    {
        yield return new WaitForSeconds(13.5f);
        yield return FinishEscapeToMenu();
    }

    private IEnumerator WaitBalloon()
    {
        yield return new WaitForSeconds(28.0f);
        yield return FinishEscapeToMenu();
    }

    private IEnumerator WaitSubmarine()
    {
        yield return new WaitForSeconds(22.5f);
        yield return FinishEscapeToMenu();
    }

    private IEnumerator FinishEscapeToMenu()
    {
        GameHUDController.Instance?.ShowTheEndBanner(true);
        yield return new WaitForSeconds(2.5f);

        float a = 0f;
        while (a < 1f)
        {
            a += Time.deltaTime * 1.2f;
            GameHUDController.Instance?.SetBlackEndVisible(true, a);
            yield return null;
        }
        yield return new WaitForSeconds(1f);
        Paused.IsPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Menu");
    }

    public void ElimBody()
    {
        if (Granny != null) Granny.SetActive(false);
        if (Grandpa != null) Grandpa.SetActive(false);
    }

    public void EscapeCoinsEarn()
    {
        int diff = DifficultyLevel.Current;
        int reward = diff switch
        {
            0 => 1,
            1 => 2,
            2 => 3,
            3 => 5,
            _ => 8
        };
        int cur = PlayerPrefs.GetInt(GameSettingsKeys.Coins, 0);
        PlayerPrefs.SetInt(GameSettingsKeys.Coins, cur + reward);
        PlayerPrefs.Save();
    }

    private void UnlockEscapeAchievements(string route)
    {
        int diff = DifficultyLevel.Current;
        bool grannyOn = GameSettingsKeys.GetBool(GameSettingsKeys.GrannyEnabled, true);
        bool grandpaOn = GameSettingsKeys.GetBool(GameSettingsKeys.GrandpaEnabled, true);
        bool grannySling = GameSettingsKeys.GetBool(GameSettingsKeys.GrannyWeapon, false);
        bool extras = GameSettingsKeys.GetBool(GameSettingsKeys.ExtrasEnabled, false);
        bool seed = GameSettingsKeys.GetBool(GameSettingsKeys.SeedSystemEnabled, false);
        int ver = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockVersionControl, false)
            ? PlayerPrefs.GetInt(GameSettingsKeys.GameVersion, 2)
            : 2;

        if (diff >= 2)
        {
            AchievementUnit.Unlock("HARD_Escape");
            if (grannyOn && grandpaOn) AchievementUnit.Unlock("HARD_Both");
        }

        if (ver == 2 && ERC != null && ERC.AllRoutesOpen)
            AchievementUnit.Unlock("AllRoutes");

        if (diff == 3) // Extreme
        {
            AchievementUnit.Unlock("EXTREME_Escape");
            if (route == "Gate") AchievementUnit.Unlock("EXTREME_Gate");
            if (route == "Train") AchievementUnit.Unlock("EXTREME_Train");
            if (route == "Balloon") AchievementUnit.Unlock("EXTREME_Balloon");
            if (route == "Submarine") AchievementUnit.Unlock("EXTREME_Submarine");
            if (!DiedOnce) AchievementUnit.Unlock("EXTREME_NoDying");
            if (grannyOn && grannySling) AchievementUnit.Unlock("EXTREME_Slingy");
            if (!UsedWPOnce) AchievementUnit.Unlock("EX_NoKilling");
            if (ticketBot == null || !ticketBot.alert) AchievementUnit.Unlock("EX_NoAlarm");
            if (extras && ver == 2 && ERC != null && ERC.AllRoutesOpen)
                AchievementUnit.Unlock("EX_AllRoutesExtras");
            if (route == "Gate" && ERC != null && ERC.TrainAvailable && alligator != null && alligator.timesHit >= 6f && ETG != null && ETG.spotted)
                AchievementUnit.Unlock("EX_Kirky");
        }
        else if (diff == 4) // Impossible
        {
            AchievementUnit.Unlock("IMP_Escape");
            if (route == "Gate") AchievementUnit.Unlock("IMP_Gate");
            if (route == "Train") AchievementUnit.Unlock("IMP_Train");
            if (route == "Balloon") AchievementUnit.Unlock("IMP_Balloon");
            if (route == "Submarine") AchievementUnit.Unlock("IMP_Submarine");
            if (!DiedOnce) AchievementUnit.Unlock("IMP_NoDying");
            if (seed) AchievementUnit.Unlock("IMP_Seed");
            if (ver == 2 && ERC != null && ERC.AllRoutesOpen) AchievementUnit.Unlock("IMP_AllRoutes");
        }
    }
}
