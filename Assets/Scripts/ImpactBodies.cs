using UnityEngine;

public class ImpactBodies : MonoBehaviour
{
    public float RadiusImpact = 5f;
    public float PushImpact = 350f;

    private void Start()
    {
        float r = RadiusImpact > 0f ? RadiusImpact : 5f;
        foreach (var col in Physics.OverlapSphere(transform.position, r))
        {
            if (col.attachedRigidbody != null && !col.CompareTag("Player"))
                col.attachedRigidbody.AddExplosionForce(PushImpact, transform.position, r);
        }
    }

    private void Update()
    {
    }
}
