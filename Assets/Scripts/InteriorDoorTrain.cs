using UnityEngine;

public class InteriorDoorTrain : MonoBehaviour
{
    public Animated anim;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && anim != null && anim.Closed)
            anim.OpenAction();
    }
}
