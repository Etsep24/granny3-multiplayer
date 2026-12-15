using UnityEngine;
using UnityEngine.AI;

public class FacilityBot : MonoBehaviour
{
    [Header("Core")]
    public Transform idlePoint;
    public NavMeshAgent agent;
    public PlayerStatus PS;

    [Header("Patrol Logic / Death / Hunt")]
    public bool travelBack;
    public bool hunting;
    public bool dead;
    public GameObject lampObject;
    public float huntingTimer;
    public float huntTimerMax = 10f;
    public float timerFadeTravel;
    public float timerFadeMaxTravel = 3f;
    public float distanceElectricCharge = 3.2f;
    public Transform player;
    public Transform playerHead;
    public Animation headUnitAnim;
    public Rigidbody[] partsDoor;
    public GameObject explosionDoor;
    public Renderer lightObjDoor;
    public Animation handsAnim;
    public GameObject deathTrigger;
    public ParticleSystem[] electricDischarge;

    [Header("Vision")]
    public Transform sight1;
    public Transform sight2;
    public LayerMask layersRay;

    [Header("SFX")]
    public GameObject patrolSFX;
    public AudioSource electricitySFX;
    public AudioClip robotDefeat;
    public bool fadingPatrolSFX;

    private void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        EnsureOnNavMesh();
        PlayHead("FacilityBotSpin");
        PlayHands("RobotArmsIdle");
    }

    private bool EnsureOnNavMesh()
    {
        if (agent == null || dead) return false;
        if (agent.enabled && agent.isOnNavMesh) return true;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 4f, NavMesh.AllAreas) ||
            (idlePoint != null && NavMesh.SamplePosition(idlePoint.position, out hit, 12f, NavMesh.AllAreas)))
        {
            transform.position = hit.position;
            if (!agent.enabled) agent.enabled = true;
            if (agent.isOnNavMesh) agent.Warp(hit.position);
            return agent.isOnNavMesh;
        }
        return false;
    }

    private void Update()
    {
        if (Paused.IsPaused || dead) return;
        EnsureOnNavMesh();

        if (PS != null && (PS.Killed || PS.IsJumpscared || PS.HidingFromHouseEnemy))
        {
            hunting = false;
            travelBack = true;
        }

        bool sees = CheckVision();
        if (sees && PS != null && !PS.HidingFromHouseEnemy)
        {
            hunting = true;
            travelBack = false;
            huntingTimer = huntTimerMax;
        }

        if (hunting && player != null && agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);

            float dist = Vector3.Distance(transform.position, player.position);
            if (dist <= distanceElectricCharge)
            {
                PlayHands("RobotArmsShoot");
                if (deathTrigger != null) deathTrigger.SetActive(true);
                if (electricitySFX != null && !electricitySFX.isPlaying) electricitySFX.Play();
                if (electricDischarge != null)
                    foreach (var p in electricDischarge) if (p != null && !p.isPlaying) p.Play();
            }
            else
            {
                PlayHands("RobotArmsAggro");
                if (deathTrigger != null) deathTrigger.SetActive(false);
            }

            if (!sees)
            {
                huntingTimer -= Time.deltaTime;
                if (huntingTimer <= 0f)
                {
                    hunting = false;
                    travelBack = true;
                }
            }
        }
        else if (travelBack && idlePoint != null && agent != null && agent.isOnNavMesh)
        {
            PlayHands("RobotArmsIdle");
            if (deathTrigger != null) deathTrigger.SetActive(false);
            agent.isStopped = false;
            agent.SetDestination(idlePoint.position);
            if (!agent.pathPending && agent.remainingDistance <= 0.6f)
                travelBack = false;
        }
    }

    private bool CheckVision()
    {
        if (playerHead == null) return false;
        return CheckRay(sight1) || CheckRay(sight2);
    }

    private bool CheckRay(Transform origin)
    {
        if (origin == null || playerHead == null) return false;
        Vector3 dir = playerHead.position - origin.position;
        if (dir.magnitude > 15f) return false;
        if (Vector3.Angle(origin.forward, dir) > 65f) return false;
        if (Physics.Raycast(origin.position, dir.normalized, out RaycastHit hit, dir.magnitude, layersRay))
            return hit.transform == playerHead || (player != null && hit.transform.IsChildOf(player));
        return true;
    }

    public void DeathUponRobot()
    {
        if (dead) return;
        dead = true;
        hunting = false;
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        PlayHead("RobotHeadBlow");
        PlayHands("RobotArmsDeath");
        if (lampObject != null) lampObject.SetActive(false);
        if (deathTrigger != null) deathTrigger.SetActive(false);
        if (patrolSFX != null) patrolSFX.SetActive(false);
        if (electricitySFX != null && electricitySFX.isPlaying) electricitySFX.Stop();
        if (electricDischarge != null)
            foreach (var p in electricDischarge) if (p != null) p.Stop();

        if (explosionDoor != null) explosionDoor.SetActive(true);
        if (partsDoor != null)
        {
            foreach (var rb in partsDoor)
            {
                if (rb == null) continue;
                rb.isKinematic = false;
                rb.AddExplosionForce(400f, transform.position, 6f);
            }
        }
        if (lightObjDoor != null && lightObjDoor.material != null)
            lightObjDoor.material.color = Color.green;

        if (robotDefeat != null) AudioSource.PlayClipAtPoint(robotDefeat, transform.position);
    }

    private void PlayHead(string clip)
    {
        if (headUnitAnim != null && headUnitAnim.GetClip(clip) != null && !headUnitAnim.IsPlaying(clip))
            headUnitAnim.Play(clip);
    }

    private void PlayHands(string clip)
    {
        if (handsAnim != null && handsAnim.GetClip(clip) != null && !handsAnim.IsPlaying(clip))
            handsAnim.CrossFade(clip, 0.15f);
    }
}
