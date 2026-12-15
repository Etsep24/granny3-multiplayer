using UnityEngine;

public class AlligatorAnims : MonoBehaviour
{
    public new AudioSource audio;
    public AudioSource attackSound;
    public AudioClip[] waterSteps;

    public void RandomWaterPatrolAlligator()
    {
        if (audio != null && waterSteps != null && waterSteps.Length > 0)
        {
            AudioClip clip = waterSteps[Random.Range(0, waterSteps.Length)];
            if (clip != null) audio.PlayOneShot(clip);
        }
    }

    public void SoundAttack()
    {
        if (attackSound != null) attackSound.Play();
    }
}
