using UnityEngine;

public class TriggerNoisyFailsafe : MonoBehaviour
{
    public Transform respawnPoint;

    private void OnTriggerStay(Collider other)
    {
        if (respawnPoint == null) return;
        if (other.attachedRigidbody != null && !other.CompareTag("Player"))
        {
            other.transform.position = respawnPoint.position;
            other.attachedRigidbody.linearVelocity = Vector3.zero;
        }
    }
}
