using UnityEngine;

public class FailsafeFallPlayer : MonoBehaviour
{
    public FallingHolder FH;
    public Transform repositionSpot;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player") || repositionSpot == null) return;
        var cc = other.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        other.transform.position = repositionSpot.position;
        if (cc != null) cc.enabled = true;
        FH?.TestStop();
    }
}
