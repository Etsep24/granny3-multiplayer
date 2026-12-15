using UnityEngine;
using Granny3OSP.Core;
using Granny3OSP.UI;

public class EndCam1_1 : MonoBehaviour
{
    public GameObject BloodScreen;
    public Gameovers GO;
    public GameObject dynamiteGranny;
    public GameObject explosion;
    public GameObject granny;
    public GameObject ragdollGranny;

    public void BloodSc() => GameHUDController.Instance?.SetEndBloodVisible(true);
    public void Fade() => CutsceneUtility.FadeBlack(this, 1f, 0f, 0.6f);
    public void FadeOut() => CutsceneUtility.FadeBlack(this, 0f, 1f, 0.65f);
    public void Send() => GO?.EndProcess();

    public void Explosion()
    {
        if (explosion != null) explosion.SetActive(true);
        if (dynamiteGranny != null) dynamiteGranny.SetActive(false);
        if (ragdollGranny != null)
        {
            if (ragdollGranny.scene.IsValid())
            {
                ragdollGranny.SetActive(true);
            }
            else if (granny != null)
            {
                Instantiate(ragdollGranny, granny.transform.position, granny.transform.rotation);
            }
        }
        if (granny != null) granny.SetActive(false);
    }
}
