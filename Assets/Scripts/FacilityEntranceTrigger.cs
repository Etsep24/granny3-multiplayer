using UnityEngine;

public class FacilityEntranceTrigger : MonoBehaviour
{
    public Camera cam;
    public bool off;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && cam != null)
            cam.enabled = !off;
    }
}
