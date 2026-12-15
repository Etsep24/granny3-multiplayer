using UnityEngine;

public class TriggerBackgroundNoise : MonoBehaviour
{
    public BGManager BGManager;
    public bool Outside;
    public bool Inside;
    public bool Facility;

    private void OnTriggerEnter(Collider other)
    {
        if (BGManager == null || !other.CompareTag("Player")) return;
        BGManager.InHouse = Inside;
        BGManager.InOutside = Outside;
        BGManager.InFacility = Facility;
    }
}
