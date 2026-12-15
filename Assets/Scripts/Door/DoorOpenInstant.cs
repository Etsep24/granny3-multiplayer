using UnityEngine;

public class DoorOpenInstant : MonoBehaviour
{
    public DoorLogic DL;

    private void OnTriggerEnter(Collider other)
    {
        if (DL == null) return;
        if (other.CompareTag("granny") || other.CompareTag("granpa"))
        {
            if (DL.Closed)
                DL.EnemyOpeningFromLockState();
        }
    }
}
