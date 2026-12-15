using UnityEngine;

public class IgnoreCollisionLogic : MonoBehaviour
{
    public Collider target;
    public Collider other;

    private void Start()
    {
        if (target != null && other != null)
            Physics.IgnoreCollision(target, other, true);
    }
}
