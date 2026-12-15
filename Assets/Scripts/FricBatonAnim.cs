using UnityEngine;

public class FricBatonAnim : MonoBehaviour
{
    public AudioClip open;
    public AudioClip soundWhoosh;
    public PickRay pickRay;

    private AudioSource _audio;

    private void Awake()
    {
        _audio = GetComponent<AudioSource>();
    }

    public void OpenBaton()
    {
        if (_audio != null && open != null) _audio.PlayOneShot(open);
    }

    public void Whoosh()
    {
        if (_audio != null && soundWhoosh != null) _audio.PlayOneShot(soundWhoosh);
    }

    public void HitAttempt()
    {
        if (pickRay != null) pickRay.AttackBaton();
    }
}
