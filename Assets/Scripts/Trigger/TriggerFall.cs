using UnityEngine;

public class TriggerFall : MonoBehaviour
{
    public bool Fell;
    public bool TriggerSound;
    public AudioClip Falls;
    public Rigidbody Rigidbody;
    public bool IsBumper;
    public GameObject[] activatedObjects;
    public bool hasNecessaryComponents;

    private void Start()
    {
        if (Rigidbody == null) Rigidbody = GetComponent<Rigidbody>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (Fell) return;
        if (other.CompareTag("Player") || other.attachedRigidbody != null)
        {
            Fell = true;
            if (Rigidbody != null)
            {
                Rigidbody.isKinematic = false;
                Rigidbody.useGravity = true;
            }
            if (TriggerSound && Falls != null)
                AudioSource.PlayClipAtPoint(Falls, transform.position);
            if (activatedObjects != null)
                foreach (var go in activatedObjects)
                    if (go != null) go.SetActive(true);
        }
    }
}
