using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NightmareMonster : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animation anim;
    public bool intimidated;
    public bool blasting;
    public bool wandering;
    public bool idle;
    public float walkRadius = 10f;
    public float idleTime = 3f;
    public float blastRecoverMax = 8f;
    public bool canBlast = true;
    public bool changingState;

    [Header("Vision")]
    public Transform visionPoint;
    public Transform playerHead;
    public float distanceVision = 12f;
    public float timerInTerritory;
    public float timerMasAggro = 2.5f;
    public GameObject noisyGranny;
    public DoorLogic prisonerDoor;

    private Coroutine _activeState;

    private void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        bool nightmareOn = GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false);
        if (!nightmareOn)
        {
            gameObject.SetActive(false);
            return;
        }

        _activeState = StartCoroutine(WanderRoutine());
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        if (blasting || intimidated) return;

        if (playerHead != null && visionPoint != null)
        {
            float dist = Vector3.Distance(visionPoint.position, playerHead.position);
            bool seesPlayer = false;
            if (dist <= distanceVision)
            {
                Vector3 dir = playerHead.position - visionPoint.position;
                if (!Physics.Raycast(visionPoint.position, dir.normalized, out RaycastHit hit, dist) || hit.transform == playerHead || hit.transform.root == playerHead.root)
                    seesPlayer = true;
            }

            if (seesPlayer)
            {
                timerInTerritory += Time.deltaTime;
                if (canBlast && timerInTerritory >= timerMasAggro && !changingState)
                {
                    if (_activeState != null) StopCoroutine(_activeState);
                    _activeState = StartCoroutine(BlastRoutine());
                }
            }
            else
            {
                timerInTerritory = Mathf.Max(0f, timerInTerritory - Time.deltaTime * 0.5f);
            }
        }
    }

    private IEnumerator WanderRoutine()
    {
        wandering = true;
        idle = false;
        PlayAnim("Monster_Walk");
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(ChooseRandomPoint());
        }

        float timer = 6f;
        while (timer > 0f && !blasting && !intimidated)
        {
            timer -= Time.deltaTime;
            if (agent != null && agent.isOnNavMesh && !agent.pathPending && agent.remainingDistance <= 0.6f)
                break;
            yield return null;
        }

        wandering = false;
        if (!blasting && !intimidated)
            _activeState = StartCoroutine(IdleRoutine());
    }

    private IEnumerator IdleRoutine()
    {
        idle = true;
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        PlayAnim("Monster_Idle");
        yield return new WaitForSeconds(Mathf.Max(1f, idleTime));
        idle = false;
        if (!blasting && !intimidated)
            _activeState = StartCoroutine(WanderRoutine());
    }

    private IEnumerator BlastRoutine()
    {
        changingState = true;
        blasting = true;
        canBlast = false;
        wandering = false;
        idle = false;

        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        PlayAnim("Monster_Intimidated");
        yield return new WaitForSeconds(0.9f);

        PlayAnim("Monster_Blast");
        if (noisyGranny != null)
            Instantiate(noisyGranny, transform.position, Quaternion.identity);

        yield return new WaitForSeconds(1.8f);
        blasting = false;
        changingState = false;
        StartCoroutine(BlastCooldown());
        _activeState = StartCoroutine(WanderRoutine());
    }

    private IEnumerator BlastCooldown()
    {
        canBlast = false;
        yield return new WaitForSeconds(Mathf.Max(3f, blastRecoverMax));
        canBlast = true;
        timerInTerritory = 0f;
    }

    public Vector3 ChooseRandomPoint()
    {
        Vector3 rand = transform.position + Random.insideUnitSphere * walkRadius;
        rand.y = transform.position.y;
        if (NavMesh.SamplePosition(rand, out NavMeshHit hit, walkRadius, NavMesh.AllAreas))
            return hit.position;
        return transform.position;
    }

    private void PlayAnim(string clipName)
    {
        if (anim == null || anim.GetClip(clipName) == null) return;
        anim.CrossFade(clipName, 0.2f);
    }
}
