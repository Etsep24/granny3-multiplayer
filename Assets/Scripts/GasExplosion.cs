using UnityEngine;

public class GasExplosion : MonoBehaviour
{
    public float RadiusImpact = 6f;
    public float PushImpact = 500f;
    public bool CanKillPlayer = true;
    public bool electricPower;
    public GameObject PlayerStatus;
    public GameObject ImpactObject;

    private bool _exploded;

    private void Start()
    {
    }

    private void Update()
    {
    }

    public void ExplodeGas()
    {
        if (_exploded) return;
        _exploded = true;
        if (ImpactObject != null) Instantiate(ImpactObject, transform.position, Quaternion.identity);

        float r = RadiusImpact > 0f ? RadiusImpact : 6f;
        Collider[] cols = Physics.OverlapSphere(transform.position, r);
        foreach (var c in cols)
        {
            if (c.attachedRigidbody != null)
                c.attachedRigidbody.AddExplosionForce(PushImpact, transform.position, r);

            if (CanKillPlayer && c.CompareTag("Player"))
            {
                var ps = PlayerStatus != null ? PlayerStatus.GetComponent<PlayerStatus>() : Object.FindFirstObjectByType<PlayerStatus>();
                ps?.NormalDeath(electricPower);
            }
        }
        gameObject.SetActive(false);
    }
}
