using UnityEngine;

public class StoneCheckPresence : MonoBehaviour
{
    public Transform repositionPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (repositionPoint == null) return;
        if (other.gameObject.name.IndexOf("Stone", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            other.transform.position = repositionPoint.position;
            var rb = other.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;
        }
    }
}
