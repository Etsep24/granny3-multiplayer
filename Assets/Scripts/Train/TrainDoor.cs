using UnityEngine;

public class TrainDoor : MonoBehaviour
{
    public Interactive ontEventLogic;
    public Animation animDoors;
    public AudioSource audioDoors;
    public AudioClip openSound;
    public AudioClip closeSound;
    public bool closed = true;
    public bool second;

    private void OnTriggerStay(Collider other)
    {
        if (!closed && other.CompareTag("Player"))
        {
            // Entering powered train initiates Train Escape
            var escapes = FindFirstObjectByType<Escapes>();
            var erc = FindFirstObjectByType<EscapeRouteChecks>();
            if (escapes != null && erc != null && erc.TrainAvailable)
                escapes.EscapeTrain();
        }
    }

    public void AnimationCall()
    {
        closed = !closed;
        if (animDoors != null)
        {
            string clip = ResolveClipName(closed);
            if (!string.IsNullOrEmpty(clip)) animDoors.Play(clip);
            else if (animDoors.clip != null) animDoors.Play();
        }
        if (audioDoors != null)
        {
            AudioClip c = closed ? closeSound : openSound;
            if (c != null) audioDoors.PlayOneShot(c);
        }
    }

    private string ResolveClipName(bool isClosing)
    {
        string[] candidates = isClosing
            ? new[] { "Close", "TrainPairClose", "TrainPairClose2" }
            : new[] { "Open", "TrainPairOpen", "TrainPairOpen2" };

        for (int i = 0; i < candidates.Length; i++)
        {
            if (animDoors.GetClip(candidates[i]) != null)
                return candidates[i];
        }
        return null;
    }
}
