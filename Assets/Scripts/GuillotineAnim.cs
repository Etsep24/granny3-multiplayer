using System.Collections;
using UnityEngine;

public class GuillotineAnim : MonoBehaviour
{
    public Animation anim;
    public GameObject Gj;
    public AudioClip SoundGuillotine;
    public GameObject CutArea;
    public GameObject NoiseOBJ;

    private bool _running;

    private void Start()
    {
        if (anim == null) anim = GetComponent<Animation>();
    }

    private void Update()
    {
    }

    public void Start1()
    {
        if (_running) return;
        _running = true;
        if (anim != null) anim.Play("giljotinOn");
        if (SoundGuillotine != null) AudioSource.PlayClipAtPoint(SoundGuillotine, transform.position);
        if (CutArea != null) CutArea.SetActive(true);
        SoundTrigger.SpawnNoise(NoiseOBJ, transform.position, Quaternion.identity);
        StartCoroutine(WaitForAnimationEnd1());
    }

    public IEnumerator WaitForAnimationEnd1()
    {
        yield return new WaitForSeconds(1.2f);
        if (CutArea != null) CutArea.SetActive(false);
        _running = false;
    }
}
