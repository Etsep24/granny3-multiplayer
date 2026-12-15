using UnityEngine;
using Granny3OSP.Core;
using Granny3OSP.UI;

public class EndCam2 : MonoBehaviour
{
    public GameObject BloodScreen;
    public Gameovers GO;
    public GameObject alligator;
    public Animation alligatorAnim;
    public Transform posMainBody;
    public Transform posBodyAnim;
    public GameObject alligatorGrowl;
    public Animation alligatorBehaviorAnim;
    public Animation grandpaAnim;
    public GameObject bloodEffect;

    public void BloodSc() => GameHUDController.Instance?.SetEndBloodVisible(true);
    public void Fade() => CutsceneUtility.FadeBlack(this, 1f, 0f, 0.6f);
    public void FadeOut() => CutsceneUtility.FadeBlack(this, 0f, 1f, 0.7f);
    public void Send() => GO?.EndProcess();

    public void StartUp()
    {
        if (alligator != null) alligator.SetActive(true);
        CutsceneUtility.PlayAnimationClip(alligatorAnim, "startAnim");
    }

    public void growlSFX()
    {
        if (alligatorGrowl != null) alligatorGrowl.SetActive(true);
    }

    public void AlligatorRepos()
    {
        if (alligator != null && posBodyAnim != null)
        {
            alligator.transform.position = posBodyAnim.position;
            alligator.transform.rotation = posBodyAnim.rotation;
        }
    }

    public void GrandpaShoot() => CutsceneUtility.PlayAnimationClip(grandpaAnim, "shootGun");

    public void BloodyEffect()
    {
        if (bloodEffect == null) return;
        if (bloodEffect.scene.IsValid())
        {
            bloodEffect.SetActive(true);
        }
        else
        {
            Transform sp = posBodyAnim != null ? posBodyAnim : (alligator != null ? alligator.transform : transform);
            Instantiate(bloodEffect, sp.position, Quaternion.identity);
        }
    }

    public void AlligatorBite() => CutsceneUtility.PlayAnimationClip(alligatorBehaviorAnim, "attack");
}
