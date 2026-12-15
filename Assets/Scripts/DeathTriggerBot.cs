using UnityEngine;

public class DeathTriggerBot : MonoBehaviour
{
    public PlayerStatus PS;
    public EnemyController EC;
    public GameObject ImpactObject;

    private void OnTriggerEnter(Collider hit)
    {
        if (!hit.CompareTag("Player")) return;
        if (ImpactObject != null) ImpactObject.SetActive(true);
        if (PS != null && !PS.Killed)
            PS.NormalDeath(true);
    }
}
