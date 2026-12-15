using UnityEngine;

public class PickGrandpa : MonoBehaviour
{
    public AI_Grandpa AI;

    private void OnTriggerStay(Collider other)
    {
        if (AI == null) return;
        var door = other.GetComponent<DoorLogic>();
        if (door != null && door.Closed && !door.Locked)
        {
            door.OpenAction();
        }
    }

    private void OnTriggerExit(Collider other)
    {
    }
}
