using System.Collections;
using UnityEngine;

public class PropaneExplosion : MonoBehaviour
{
    public float PushImpact = 500f;
    public bool CanKillPlayer = true;
    public GameObject PlayerStatus;
    public GameObject EC;
    public GameObject ImpactObject;
    public float deathTimer = 4f;
    public bool availableLethal;

    private bool _exploded;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.25f);
        availableLethal = true;
    }

    public void Boom()
    {
        if (_exploded) return;
        _exploded = true;
        if (ImpactObject != null) Instantiate(ImpactObject, transform.position, Quaternion.identity);

        Collider[] cols = Physics.OverlapSphere(transform.position, 6f);
        foreach (var c in cols)
        {
            if (c.attachedRigidbody != null)
                c.attachedRigidbody.AddExplosionForce(PushImpact, transform.position, 6f);

            if (CanKillPlayer && availableLethal && c.CompareTag("Player"))
            {
                var ps = PlayerStatus != null ? PlayerStatus.GetComponent<PlayerStatus>() : Object.FindFirstObjectByType<PlayerStatus>();
                ps?.NormalDeath(false);
            }

            var ec = EC != null ? EC.GetComponent<EnemyController>() : Object.FindFirstObjectByType<EnemyController>();
            if (c.GetComponentInParent<AI_Granny>() != null) ec?.GrannyDeathS(0, false);
            if (c.GetComponentInParent<AI_Grandpa>() != null) ec?.GrandpaDeathS(0, false);
        }

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider hit)
    {
        if (!availableLethal) return;
        if (hit.GetComponent<StoneLogic>() != null || hit.GetComponent<GrenadeBoom>() != null)
            Boom();
    }
}
