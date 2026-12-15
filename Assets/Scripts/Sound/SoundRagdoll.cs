using UnityEngine;

public class SoundRagdoll : MonoBehaviour
{
    public AudioSource Sound;

    public void PlayS()
    {
        if (Sound != null) Sound.Play();
    }
}
