using UnityEngine;

public class FurnitureUnit : MonoBehaviour
{
    public Vector3 InitialPosition;
    public Quaternion InitialRotation;
    public bool WithRigidbody;
    public SoundTrigger ST;

    private void Start()
    {
        InitialPosition = transform.position;
        InitialRotation = transform.rotation;
    }

    public void CleanUpFurniture()
    {
        transform.position = InitialPosition;
        transform.rotation = InitialRotation;
        if (WithRigidbody)
        {
            var rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }
}
