using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SpectralCrow : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animation birdAnim;
    public Transform[] randomTravelPoints;
    public int currentWaypointIndex;
    public int waypointNumberSelect;
    public float redecideRouteDistance = 1.5f;
    public PickRay pickRay;
    public ScreenEffects SE;

    private bool _scaring;

    private void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (birdAnim != null && birdAnim.GetClip("fly") != null)
            birdAnim.Play("fly");
        RandomWaypoint();
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        if (agent == null || !agent.isOnNavMesh || randomTravelPoints == null || randomTravelPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= redecideRouteDistance)
            RandomWaypoint();
    }

    private IEnumerator OnTriggerEnter(Collider other)
    {
        if (_scaring || !other.CompareTag("Player")) yield break;
        _scaring = true;
        if (SE != null) SE.HurtPlayer();
        if (birdAnim != null && birdAnim.GetClip("attack_0") != null)
            birdAnim.Play("attack_0");
        yield return new WaitForSeconds(1.2f);
        if (birdAnim != null && birdAnim.GetClip("fly") != null)
            birdAnim.Play("fly");
        RandomWaypoint();
        yield return new WaitForSeconds(1.5f);
        _scaring = false;
    }

    public void RandomWaypoint()
    {
        if (randomTravelPoints == null || randomTravelPoints.Length == 0 || agent == null || !agent.isOnNavMesh) return;
        waypointNumberSelect = Random.Range(0, randomTravelPoints.Length);
        if (waypointNumberSelect == currentWaypointIndex && randomTravelPoints.Length > 1)
            waypointNumberSelect = (currentWaypointIndex + 1) % randomTravelPoints.Length;
        currentWaypointIndex = waypointNumberSelect;
        if (randomTravelPoints[currentWaypointIndex] != null)
            agent.SetDestination(randomTravelPoints[currentWaypointIndex].position);
    }
}
