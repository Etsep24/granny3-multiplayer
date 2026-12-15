using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Granny3OSP.Core;

public class SubmarineAnimationEvents : MonoBehaviour
{
    public GameObject effectBelowEnable;
    public Animation propeller;
    public Transform alligator;
    public GameObject waterSubAccess;
    public GameObject camSubAccess;
    public GameObject camSubmarine;
    public AudioSource propellerAudio;
    public GameObject escapeMusic;

    public void SubmarinePropellerWork()
    {
        if (propellerAudio != null) propellerAudio.Play();
        StartCoroutine(timerPropellerFull());
    }

    private IEnumerator timerPropellerFull()
    {
        CutsceneUtility.PlayAnimationClip(propeller, "PropellerMove");
        yield return new WaitForSeconds(2f);
    }

    public void EffectBelow()
    {
        if (effectBelowEnable != null) effectBelowEnable.SetActive(true);
    }

    public void AngleSwitch()
    {
        if (camSubAccess != null) camSubAccess.SetActive(false);
        if (camSubmarine != null)
        {
            CutsceneUtility.ActivateCutsceneRoot(camSubmarine, 12);
            var vol = camSubmarine.GetComponent<Volume>();
            if (vol != null) vol.enabled = true;
        }
    }

    public void EscapeMusicOn()
    {
        if (escapeMusic != null) escapeMusic.SetActive(true);
    }
}
