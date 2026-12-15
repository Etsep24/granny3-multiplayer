using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class TicketControlBot : MonoBehaviour
{
    [Header("Core")]
    public Transform idlePoint;
    public NavMeshAgent agent;
    public PlayerStatus PS;

    [Header("Patrol Logic / Death / Hunt")]
    public bool travelBack;
    public bool hunting;
    public bool alert;
    public float blowsStruck;
    public bool dead;
    public bool gaveTicket;
    public bool ticketStartedAction;
    public bool ticketTravel;
    public GameObject smokeDeath1;
    public GameObject smokeDeath2;
    public GameObject smokeDeath3;
    public GameObject lampObject;
    public float huntingTimer;
    public float huntTimerMax = 12f;
    public float timerFadeTravel;
    public float timerFadeMaxTravel = 4f;
    public float timerAlert;
    public float timerAlertMax = 3f;
    public Transform player;
    public Transform playerHead;
    public Animation headUnitAnim;
    public GameObject doorActivator;
    public GameObject triggerNoisy;
    public GameObject smokeParticlesFlyOff;

    [Header("Vision")]
    public Transform sight1;
    public Transform sight2;
    public LayerMask layersRay;

    [Header("Helpful")]
    public Transform activatePoint;
    public RegPuzzle actionDoorActivatorTrains;
    public GameObject ticketTrain;

    [Header("SFX")]
    public GameObject patrolSFX;
    public GameObject alarmSFX;
    public GameObject ticketSFX;
    public AudioClip robotDefeat;
    public bool fadingPatrolSFX;
    public bool alarmSoundedOnce;
    public Transform SPNoisy;
    public GameObject noisyGrandpa;
    public GameObject noisyGranny;

    private float _alarmTimer;

    private void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (headUnitAnim != null && headUnitAnim.GetClip("RobotHeadSpin") != null)
            headUnitAnim.Play("RobotHeadSpin");
        SetDoorActivatorPickable(false);
    }

    private void SetDoorActivatorPickable(bool pickable)
    {
        if (doorActivator == null) return;
        foreach (var col in doorActivator.GetComponentsInChildren<Collider>(true))
            col.enabled = pickable;
    }

    public void GiveTicket()
    {
        if (dead || gaveTicket) return;
        gaveTicket = true;
        hunting = false;
        alert = false;
    }

    private void Update()
    {
        if (Paused.IsPaused || dead) return;

        if (PS != null && PS.HasTrainTicket && !gaveTicket && !ticketStartedAction && player != null &&
            Vector3.Distance(transform.position, player.position) <= 2.4f)
        {
            PS.ConsumeTrainTicket();
            GiveTicket();
            return;
        }

        if (gaveTicket && !ticketStartedAction)
        {
            ticketStartedAction = true;
            StartCoroutine(ActivateTicket());
            return;
        }

        if (ticketTravel || ticketStartedAction) return;

        if (PS != null && (PS.Killed || PS.IsJumpscared || PS.HidingFromHouseEnemy))
        {
            hunting = false;
            alert = false;
        }

        bool seesPlayer = CheckVision();
        if (seesPlayer && PS != null && !PS.HidingFromHouseEnemy)
        {
            hunting = true;
            travelBack = false;
            huntingTimer = huntTimerMax;
            if (!alarmSoundedOnce)
            {
                alarmSoundedOnce = true;
                StartCoroutine(AlertActivate());
                StartCoroutine(AlarmSound());
            }
        }

        if (hunting && player != null && agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            if (!seesPlayer)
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
            agent.isStopped = false;
            agent.SetDestination(idlePoint.position);
            if (!agent.pathPending && agent.remainingDistance <= 0.6f)
            {
                travelBack = false;
                alarmSoundedOnce = false;
            }
        }

        if (_alarmTimer > 0f)
            _alarmTimer -= Time.deltaTime;
    }

    private bool CheckVision()
    {
        if (playerHead == null) return false;
        return CheckSingleSight(sight1) || CheckSingleSight(sight2);
    }

    private bool CheckSingleSight(Transform origin)
    {
        if (origin == null || playerHead == null) return false;
        Vector3 dir = playerHead.position - origin.position;
        if (dir.magnitude > 16f) return false;
        if (Vector3.Angle(origin.forward, dir) > 65f) return false;
        if (Physics.Raycast(origin.position, dir.normalized, out RaycastHit hit, dir.magnitude, layersRay))
            return hit.transform == playerHead || (player != null && hit.transform.IsChildOf(player));
        return true;
    }

    public void SilentButDeadly()
    {
        StartCoroutine(TicketInsertionRobo());
    }

    public void DeathUponRobot()
    {
        if (dead) return;
        blowsStruck += 1f;
        dead = true;
        hunting = false;
        alert = false;
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        if (headUnitAnim != null && headUnitAnim.GetClip("RobotHeadBlow") != null)
            headUnitAnim.Play("RobotHeadBlow");
        if (smokeDeath1 != null) smokeDeath1.SetActive(true);
        if (smokeDeath2 != null) smokeDeath2.SetActive(true);
        if (smokeDeath3 != null) smokeDeath3.SetActive(true);
        if (smokeParticlesFlyOff != null) smokeParticlesFlyOff.SetActive(true);
        if (lampObject != null) lampObject.SetActive(false);
        if (patrolSFX != null) patrolSFX.SetActive(false);
        if (alarmSFX != null) alarmSFX.SetActive(false);
        if (doorActivator != null)
        {
            doorActivator.SetActive(true);
            SetDoorActivatorPickable(true);
        }
        if (robotDefeat != null) AudioSource.PlayClipAtPoint(robotDefeat, transform.position);
    }

    private IEnumerator ActivateTicket()
    {
        ticketTravel = true;
        if (ticketSFX != null) ticketSFX.SetActive(true);
        if (agent != null && agent.isOnNavMesh && activatePoint != null)
        {
            agent.isStopped = false;
            agent.SetDestination(activatePoint.position);
            while (agent.pathPending || agent.remainingDistance > 0.6f)
                yield return null;
            agent.isStopped = true;
        }
        yield return StartCoroutine(TicketInsertionRobo());
    }

    private IEnumerator TicketInsertionRobo()
    {
        if (ticketTrain != null)
        {
            ticketTrain.SetActive(true);
            var anim = ticketTrain.GetComponent<Animation>();
            if (anim != null) anim.Play();
        }
        yield return new WaitForSeconds(1.2f);
        if (doorActivator != null)
        {
            doorActivator.SetActive(true);
            SetDoorActivatorPickable(true);
        }
        if (actionDoorActivatorTrains != null && actionDoorActivatorTrains.enabled)
        {
            actionDoorActivatorTrains.performedAction = true;
            actionDoorActivatorTrains.performedEvent?.Invoke();
            if (actionDoorActivatorTrains.isTimed)
                actionDoorActivatorTrains.StartCoroutine(actionDoorActivatorTrains.InitiateTimedEvent());
        }
        ticketTravel = false;
        travelBack = true;
    }

    private IEnumerator AlertActivate()
    {
        alert = true;
        if (SPNoisy != null)
        {
            SoundTrigger.SpawnNoise(noisyGranny, SPNoisy.position, Quaternion.identity);
            SoundTrigger.SpawnNoise(noisyGrandpa, SPNoisy.position, Quaternion.identity);
        }
        else if (triggerNoisy != null)
        {
            triggerNoisy.SetActive(true);
        }
        yield return new WaitForSeconds(Mathf.Max(1f, timerAlertMax));
        alert = false;
    }

    private IEnumerator AlarmSound()
    {
        if (alarmSFX != null) alarmSFX.SetActive(true);
        yield return new WaitForSeconds(4f);
        if (alarmSFX != null) alarmSFX.SetActive(false);
    }
}
