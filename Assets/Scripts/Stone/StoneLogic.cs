using System.Collections;
using UnityEngine;

public class StoneLogic : MonoBehaviour
{
    public bool canHurtGeneral = true;
    public bool canHurtPlayer;
    public GameObject EnemyControl;
    public GameObject PS;
    public GameObject smoke;

    private EnemyController _ec;
    private PlayerStatus _ps;

    private void Start()
    {
        _ec = EnemyControl != null ? EnemyControl.GetComponent<EnemyController>() : Object.FindFirstObjectByType<EnemyController>();
        _ps = PS != null ? PS.GetComponent<PlayerStatus>() : Object.FindFirstObjectByType<PlayerStatus>();
        StartCoroutine(TimerEndOffAbility());
    }

    private void OnTriggerEnter(Collider hit)
    {
        if (Paused.IsPaused) return;

        if (canHurtGeneral)
        {
            var granny = hit.GetComponentInParent<AI_Granny>();
            if (granny != null)
            {
                canHurtGeneral = false;
                _ec?.GrannyDeathS(0, true);
                if (smoke != null) Instantiate(smoke, transform.position, Quaternion.identity);
                Destroy(gameObject);
                return;
            }

            var grandpa = hit.GetComponentInParent<AI_Grandpa>();
            if (grandpa != null)
            {
                canHurtGeneral = false;
                _ec?.GrandpaDeathS(0, true);
                if (smoke != null) Instantiate(smoke, transform.position, Quaternion.identity);
                Destroy(gameObject);
                return;
            }

            var crow = hit.GetComponentInParent<CrowChimney>();
            if (crow != null)
            {
                canHurtGeneral = false;
                crow.HurtBird();
                Destroy(gameObject);
                return;
            }

            var alli = hit.GetComponentInParent<AI_Alligator>();
            if (alli != null)
            {
                canHurtGeneral = false;
                alli.HurtAlligatorWeapon();
                Destroy(gameObject);
                return;
            }
        }

        if (canHurtPlayer && hit.CompareTag("Player"))
        {
            canHurtPlayer = false;
            _ps?.DamageFeet();
            Destroy(gameObject);
        }
    }

    private IEnumerator TimerEndOffAbility()
    {
        yield return new WaitForSeconds(0.35f);
        canHurtGeneral = false;
        canHurtPlayer = false;
        Destroy(gameObject, 2.5f);
    }
}
