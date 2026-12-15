using UnityEngine;
using Granny3OSP.Core;
using Granny3OSP.UI;

public class EndCam1 : MonoBehaviour
{
    public GameObject BloodScreen;
    public Gameovers GO;
    public GameObject dynamiteGranny;
    public GameObject differentPov;
    public GameObject grandpa;

    public void BloodSc() => GameHUDController.Instance?.SetEndBloodVisible(true);
    public void Fade() => CutsceneUtility.FadeBlack(this, 1f, 0f, 0.7f);
    public void FadeOut() => CutsceneUtility.FadeBlack(this, 0f, 1f, 0.7f);
    public void Send() => GO?.EndProcess();

    public void DynamiteAppear()
    {
        if (dynamiteGranny != null) dynamiteGranny.SetActive(true);
    }

    public void DynamiteFused() { }

    public void GrandpaSpawn()
    {
        if (grandpa != null)
        {
            grandpa.SetActive(true);
            var anim = grandpa.GetComponentInChildren<Animation>();
            if (anim != null && anim.GetClip("LookInCar") != null)
                anim.Play("LookInCar");
        }
    }

    public void SwitchPOV()
    {
        if (differentPov != null)
        {
            CutsceneUtility.ActivateCutsceneRoot(differentPov, 12);
            gameObject.SetActive(false);
        }
    }
}
