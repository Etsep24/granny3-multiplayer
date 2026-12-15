using UnityEngine;

public class MoonlightStateTrigger : MonoBehaviour
{
    public GameObject moonlight;
    public bool OffState;

    private void OnTriggerStay(Collider other)
    {
        if (moonlight == null || !other.CompareTag("Player")) return;
        moonlight.SetActive(!OffState);
    }
}
