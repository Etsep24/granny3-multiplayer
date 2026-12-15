using UnityEngine;

public class TriggerLethalWater : MonoBehaviour
{
    public AI_Alligator alligator;
    public AudioClip water;
    public AudioClip playerWater;
    public EnemyController EC;
    public Transform teleportStonePoint;
    public GameObject momInCellarBody;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerWater != null) AudioSource.PlayClipAtPoint(playerWater, other.transform.position);
            alligator?.BeastAwaken();
        }
        else if (other.attachedRigidbody != null)
        {
            if (water != null) AudioSource.PlayClipAtPoint(water, other.transform.position);
            if (other.gameObject.name.IndexOf("Stone", System.StringComparison.OrdinalIgnoreCase) >= 0 && teleportStonePoint != null)
            {
                other.transform.position = teleportStonePoint.position;
                other.attachedRigidbody.linearVelocity = Vector3.zero;
            }
        }
    }
}
