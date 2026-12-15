using UnityEngine;
using Granny3OSP.Core;
using Granny3OSP.UI;

public class EndCam3 : MonoBehaviour
{
    public GameObject BloodScreen;
    public Gameovers GO;
    public Animation trainAnim;
    public Animation grandpaAnim;

    public void BloodSc() => GameHUDController.Instance?.SetEndBloodVisible(true);
    public void Fade() => CutsceneUtility.FadeBlack(this, 1f, 0f, 0.7f);
    public void FadeOut() => CutsceneUtility.FadeBlack(this, 0f, 1f, 0.7f);
    public void Send() => GO?.EndProcess();
    public void MoveTrain() => CutsceneUtility.PlayAnimationClip(trainAnim);
    public void GranpdaDance() => CutsceneUtility.PlayAnimationClip(grandpaAnim, "Grandpa_Dancing");
}
