using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Granny3OSP.Core;
using Granny3OSP.UI;

public class Gameovers : MonoBehaviour
{
    public GameObject Scene1;
    public GameObject Scene2;
    public GameObject Scene3;
    public GameObject mobileFPS;
    public GameObject carGameOverMusic;
    public GameObject roofGameOverMusic;
    public GameObject trainGameOverMusic;
    public GameObject GrannyStuff;
    public GameObject GrandpaStuff;
    public GameObject GrannyThere;
    public GameObject Granpa;
    public Transform PosGrannyEnd_Car;
    public Transform PosGrandpaEnd_Car;
    public Transform PosGrannyEnd_Roof;
    public Transform PosGrandpaEnd_Roof;
    public Transform PosGrannyEnd_Train;
    public Transform PosGrandpaEnd_Train;
    public GameObject BG;
    public GameObject OldB;
    public GameObject GameOverBox;
    public bool Fadin;
    public Color BlackColor = Color.black;
    public bool AbleBlack;
    public float Speed = 1.2f;
    public float Speed2 = 1f;
    public GameObject TextEnd;
    public GameObject BGN;
    public GameObject MainUIElem;
    public Transform train;
    public GameObject moonlight;

    private bool _triggered;
    private bool _endProcessStarted;

    public void GameOverCall()
    {
        if (_triggered) return;
        _triggered = true;
        StartCoroutine(GameOverStart());
    }

    public void EndProcess()
    {
        if (_endProcessStarted) return;
        _endProcessStarted = true;
        StartCoroutine(EndOver());
    }

    private IEnumerator GameOverStart()
    {
        CutsceneUtility.DisablePlayerForCutscene(mobileFPS);
        GameHUDController.Instance?.SetMainHudVisible(false);
        GameHUDController.Instance?.SetBlackStartAlpha(0f);
        GameHUDController.Instance?.SetBlackEndVisible(true, 1f);
        if (BG != null) BG.SetActive(false);

        int pick = Random.Range(0, 3);
        if (Scene1 != null) Scene1.SetActive(false);
        if (Scene2 != null) Scene2.SetActive(false);
        if (Scene3 != null) Scene3.SetActive(false);

        if (GrannyStuff != null) GrannyStuff.SetActive(true);
        if (GrandpaStuff != null) GrandpaStuff.SetActive(true);

        Transform gt = pick == 0 ? PosGrannyEnd_Car : (pick == 1 ? PosGrannyEnd_Roof : PosGrannyEnd_Train);
        Transform gpt = pick == 0 ? PosGrandpaEnd_Car : (pick == 1 ? PosGrandpaEnd_Roof : PosGrandpaEnd_Train);
        CutsceneUtility.PlaceCutsceneCharacter(GrannyThere, gt, "Granny_Idle");
        CutsceneUtility.PlaceCutsceneCharacter(Granpa, gpt, "Grandpa_Idle");

        if (pick == 0)
        {
            if (carGameOverMusic != null) carGameOverMusic.SetActive(true);
            var cam1 = Scene1 != null ? Scene1.GetComponentInChildren<EndCam1>(true) : null;
            if (cam1 != null)
            {
                cam1.gameObject.SetActive(true);
                if (cam1.differentPov != null) cam1.differentPov.SetActive(false);
            }
            CutsceneUtility.ActivateCutsceneRoot(Scene1);
        }
        else if (pick == 1)
        {
            if (roofGameOverMusic != null) roofGameOverMusic.SetActive(true);
            CutsceneUtility.ActivateCutsceneRoot(Scene2);
        }
        else
        {
            if (trainGameOverMusic != null) trainGameOverMusic.SetActive(true);
            CutsceneUtility.ActivateCutsceneRoot(Scene3);
        }

        // Smooth fade-in from black if the clip's own Fade event did not already clear it
        yield return new WaitForSeconds(0.25f);
        float a = 1f;
        while (a > 0f && !_endProcessStarted)
        {
            a -= Time.deltaTime * Mathf.Max(0.8f, Speed);
            GameHUDController.Instance?.SetBlackEndVisible(a > 0.005f, a);
            yield return null;
        }
        if (!_endProcessStarted)
            GameHUDController.Instance?.SetBlackEndVisible(false, 0f);

        // Wait for AnimationEvent Send() to call EndProcess() cleanly, with failsafe timeout
        float maxWait = 30f;
        while (!_endProcessStarted && maxWait > 0f)
        {
            maxWait -= Time.deltaTime;
            yield return null;
        }

        if (!_endProcessStarted)
            EndProcess();
    }

    private IEnumerator EndOver()
    {
        GameHUDController.Instance?.ShowGameOverBanner(true);
        yield return new WaitForSeconds(2.5f);

        float a = 0f;
        while (a < 1f)
        {
            a += Time.deltaTime * Mathf.Max(0.8f, Speed2);
            GameHUDController.Instance?.SetBlackEndVisible(true, a);
            yield return null;
        }

        yield return new WaitForSeconds(1.2f);
        Paused.IsPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Menu");
    }
}
