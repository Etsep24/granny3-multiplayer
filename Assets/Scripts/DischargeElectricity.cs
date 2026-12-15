using System.Collections;
using UnityEngine;

public class DischargeElectricity : MonoBehaviour
{
    public bool ableToImpact;
    public float timerStartTrigger = 0.2f;
    public GameObject EC;
    public GameObject magicBlast;

    private IEnumerator Start()
    {
        ableToImpact = false;
        yield return new WaitForSeconds(Mathf.Max(0.05f, timerStartTrigger));
        ableToImpact = true;
    }

    public void OnTriggerStay(Collider hit)
    {
        if (!ableToImpact) return;

        if (hit.CompareTag("Player"))
        {
            ableToImpact = false;
            var ps = Object.FindFirstObjectByType<PlayerStatus>();
            ps?.NormalDeath(true);
            return;
        }

        var ec = EC != null ? EC.GetComponent<EnemyController>() : Object.FindFirstObjectByType<EnemyController>();
        if (hit.GetComponentInParent<AI_Granny>() != null)
        {
            ableToImpact = false;
            ec?.GrannyDeathS(magicBlast != null ? 1 : 0, false);
        }
        else if (hit.GetComponentInParent<AI_Grandpa>() != null)
        {
            ableToImpact = false;
            ec?.GrandpaDeathS(magicBlast != null ? 1 : 0, false);
        }
    }
}
