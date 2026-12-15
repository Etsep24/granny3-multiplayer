using UnityEngine;

public class SoundInitiate : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip Clip1;
    public AudioClip Clip2;
    public AudioClip Clip3;
    public Animation ItemSpin;
    public ParticleSystem P;
    public GameObject ItemText;

    public void SoundPlay1()
    {
        if (Audio != null && Clip1 != null) Audio.PlayOneShot(Clip1);
        if (ItemSpin != null) ItemSpin.Play();
        if (P != null) P.Play();
    }

    public void SoundPlay2()
    {
        if (Audio != null && Clip2 != null) Audio.PlayOneShot(Clip2);
    }

    public void SoundPlay3()
    {
        if (Audio != null && Clip3 != null) Audio.PlayOneShot(Clip3);
    }
}
