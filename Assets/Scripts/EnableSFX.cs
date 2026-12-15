using UnityEngine;

public class EnableSFX : MonoBehaviour
{
    public GameObject triggerSFXDrop;

    public void EnableDropSound()
    {
        if (triggerSFXDrop != null)
            triggerSFXDrop.SetActive(true);
    }
}
