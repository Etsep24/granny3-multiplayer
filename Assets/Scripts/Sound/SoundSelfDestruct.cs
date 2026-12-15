using UnityEngine;

public class SoundSelfDestruct : MonoBehaviour
{
    public bool AbleToDestruct;
    public AudioSource Audio;

    private void Update()
    {
        if (AbleToDestruct && (Audio == null || !Audio.isPlaying))
            Destroy(gameObject);
    }
}
