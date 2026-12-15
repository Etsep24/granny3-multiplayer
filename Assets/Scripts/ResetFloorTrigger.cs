using UnityEngine;

public class ResetFloorTrigger : MonoBehaviour
{
    public AudioClip water;
    public GameObject momInCellarBody;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var fps = other.GetComponent<MobileFPS>() ?? other.GetComponentInParent<MobileFPS>();
            if (fps != null) fps.enabled = true;
        }
        else if (momInCellarBody != null && other.gameObject == momInCellarBody)
        {
            if (water != null) AudioSource.PlayClipAtPoint(water, other.transform.position);
        }
    }
}
