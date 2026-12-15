using UnityEngine;

public class ShootLogic : MonoBehaviour
{
    public GameObject Smoke;
    public GameObject SpawnImpact;
    public AudioClip ImpactS;
    public AudioClip ShootS;
    public Transform Player;
    public Transform Rotater;
    public Transform Spawner;
    public float waiting;
    public float MaxWait = 2.5f;
    public float Distance = 22f;
    public Transform Target;
    public bool Shooting;
    public float ShootSpeed = 6f;
    public AudioSource Shot;
    public EnemyController EC;
    public PlayerStatus Status;
    public GameObject Impactus;
    public Transform SpineGrandpa;
    public GameObject BloodEffect;
    public WindowJumping WJ;
    public LayerMask LayersShoot;
    public GameObject ExplosionGas;
    public bool CanPlayerGetShoot = true;

    private void Start()
    {
        waiting = 0f;
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        if (waiting > 0f)
            waiting -= Time.deltaTime;

        if (Shooting && SpineGrandpa != null && Player != null)
        {
            Vector3 dir = Player.position - SpineGrandpa.position;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                SpineGrandpa.rotation = Quaternion.Slerp(SpineGrandpa.rotation, targetRot, Time.deltaTime * ShootSpeed);
            }
        }
    }

    public void Shoot()
    {
        if (waiting > 0f) return;
        waiting = MaxWait > 0f ? MaxWait : 2f;

        if (Shot != null && ShootS != null)
            Shot.PlayOneShot(ShootS);

        Vector3 origin = Spawner != null ? Spawner.position : transform.position;
        if (Smoke != null)
            Instantiate(Smoke, origin, Quaternion.identity);

        Vector3 dir = Player != null ? (Player.position - origin).normalized : transform.forward;
        if (Rotater != null)
            Rotater.rotation = Quaternion.LookRotation(dir);

        int mask = LayersShoot.value != 0 ? LayersShoot.value : ~0;
        RaycastHit[] hits = Physics.RaycastAll(origin, dir, Distance > 0f ? Distance : 25f, mask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit hit = hits[i];
            if (hit.collider == null || hit.collider.transform.IsChildOf(transform.root))
                continue;

            if (SpawnImpact != null)
                Instantiate(SpawnImpact, hit.point, Quaternion.LookRotation(hit.normal));

            if (ImpactS != null)
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);

            if (hit.collider.CompareTag("Player") && CanPlayerGetShoot)
            {
                if (BloodEffect != null)
                {
                    if (Status != null) Status.SpawnTrackedBloodEffect(BloodEffect, hit.point);
                    else Instantiate(BloodEffect, hit.point, Quaternion.identity);
                }
                Status?.GunshotDeath();
            }
            else if (hit.collider.GetComponent<GasExplosion>() is GasExplosion gas)
            {
                gas.ExplodeGas();
            }
            else if (hit.collider.GetComponent<PropaneExplosion>() is PropaneExplosion prop)
            {
                prop.Boom();
            }
            break;
        }
    }
}
