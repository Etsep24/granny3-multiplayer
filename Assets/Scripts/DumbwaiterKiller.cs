using UnityEngine;

public class DumbwaiterKiller : MonoBehaviour
{
    public PlayerStatus Status;

    private void Start()
    {
    }

    private void Update()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && Status != null && !Status.Killed)
            Status.KnockDeath();
    }
}
