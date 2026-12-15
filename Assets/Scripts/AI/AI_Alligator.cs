using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AI_Alligator : MonoBehaviour
{
    [Header("Core")]
    public NavMeshAgent agent;
    public Animation animAlli;
    public PlayerStatus PS;
    public bool awakens;
    public bool hurt;
    public bool onHunt;
    public bool killingPlayer;
    public float timerDeathPlayer;
    public float detectDistanceAttack = 2.6f;
    public Transform player;
    public MeshCollider waterCollision;
    public float timesHit;
    public EscapeRouteChecks ERC;

    [Header("SFX")]
    public AudioSource ascendAudio;
    public AudioSource hurtAudio;
    public AudioSource aggroAudio;
    public AudioClip waterSplash;

    [Header("Awakening")]
    public Transform awakePoint;
    public Animation positionAnim;

    private bool _dead;
    private Vector3 _patrolTarget;
    private float _patrolTimer;

    private void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        PlayClip("idle");
        PickPatrolPoint();
    }

    private void Update()
    {
        if (Paused.IsPaused || _dead) return;
        if (!awakens || hurt || killingPlayer) return;
        if (PS != null && (PS.Killed || PS.IsJumpscared)) return;

        if (onHunt && player != null)
        {
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }

            PlayClip("walk");

            float dist = Vector3.Distance(transform.position, player.position);
            if (dist <= detectDistanceAttack)
            {
                killingPlayer = true;
                StartCoroutine(AttackRoutine());
            }
        }
        else
        {
            _patrolTimer -= Time.deltaTime;
            if (agent != null && agent.isOnNavMesh && (!agent.hasPath || agent.remainingDistance <= 1f || _patrolTimer <= 0f))
                PickPatrolPoint();

            PlayClip("walk");
        }
    }

    private void PickPatrolPoint()
    {
        _patrolTimer = 6f;
        if (agent == null || !agent.isOnNavMesh) return;
        Vector3 center = awakePoint != null ? awakePoint.position : transform.position;
        Vector3 rand = center + Random.insideUnitSphere * 8f;
        rand.y = center.y;
        if (NavMesh.SamplePosition(rand, out NavMeshHit hit, 8f, NavMesh.AllAreas))
        {
            _patrolTarget = hit.position;
            agent.SetDestination(_patrolTarget);
        }
    }

    public void BeastAwaken()
    {
        if (awakens || _dead) return;
        awakens = true;
        onHunt = true;
        if (ascendAudio != null) ascendAudio.Play();
        if (aggroAudio != null) aggroAudio.Play();
        if (positionAnim != null) positionAnim.Play();
        StartCoroutine(PrepareToAttack());
    }

    public void HurtAlligatorWeapon()
    {
        if (_dead) return;
        timesHit += 1f;
        if (hurtAudio != null) hurtAudio.Play();

        if (timesHit >= 2f)
        {
            StartCoroutine(AlligatorFadeOutExternalDeath());
        }
        else
        {
            StartCoroutine(HurtAlligator());
        }
    }

    private IEnumerator AttackRoutine()
    {
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        PlayClip("attack");
        if (aggroAudio != null) aggroAudio.Play();

        if (PS != null)
            PS.SquidDeath();

        yield return new WaitForSeconds(Mathf.Max(1.5f, timerDeathPlayer));
        killingPlayer = false;
    }

    private IEnumerator AlligatorFadeOutExternalDeath()
    {
        _dead = true;
        onHunt = false;
        PlayClip("hit");
        if (waterCollision != null) waterCollision.enabled = false;
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;

        float t = 0f;
        Vector3 startPos = transform.position;
        while (t < 2f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, startPos + Vector3.down * 3f, t / 2f);
            yield return null;
        }
        gameObject.SetActive(false);
    }

    private IEnumerator HurtAlligator()
    {
        hurt = true;
        onHunt = false;
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        PlayClip("hit");
        yield return new WaitForSeconds(3.5f);
        hurt = false;
        if (!_dead && awakens)
        {
            onHunt = true;
            if (agent != null && agent.isOnNavMesh) agent.isStopped = false;
        }
    }

    private IEnumerator PrepareToAttack()
    {
        yield return new WaitForSeconds(1.2f);
        if (awakePoint != null && agent != null && agent.isOnNavMesh)
            agent.SetDestination(awakePoint.position);
        onHunt = true;
    }

    private void PlayClip(string clipName)
    {
        if (animAlli == null || animAlli.GetClip(clipName) == null) return;
        if (!animAlli.IsPlaying(clipName))
            animAlli.CrossFade(clipName, 0.15f);
    }
}
