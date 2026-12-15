using UnityEngine;

public class FootStep : MonoBehaviour
{
    public AudioClip W1, W2, W3, W4, W5;
    public AudioClip W1M, W2M, W3M, W4M, W5M;
    public AudioClip O1, O2, O3, O4, O5;
    public AudioClip S1, S2, S3, S4;
    public AudioSource FeetManager;
    public bool Water;
    public bool Outside;
    public bool House = true;

    public void PlaySound()
    {
        if (FeetManager == null) return;

        AudioClip[] pool;
        if (Water)
        {
            pool = new[] { S1, S2, S3, S4 };
        }
        else if (Outside)
        {
            pool = new[] { O1, O2, O3, O4, O5 };
        }
        else
        {
            bool limping = GameSettingsKeys.GetBool(GameSettingsKeys.LimpingEnabled, true);
            pool = limping ? new[] { W1M, W2M, W3M, W4M, W5M } : new[] { W1, W2, W3, W4, W5 };
        }

        AudioClip chosen = null;
        for (int tries = 0; tries < 5 && chosen == null; tries++)
            chosen = pool[Random.Range(0, pool.Length)];

        if (chosen != null)
            FeetManager.PlayOneShot(chosen);
    }
}
