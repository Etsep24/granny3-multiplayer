using UnityEngine;

public class EffectImpactCrystals : MonoBehaviour
{
    public float RadiusImpact = 4f;
    public float PushImpact = 250f;

    private void Start()
    {
        float r = RadiusImpact > 0f ? RadiusImpact : 4f;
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
