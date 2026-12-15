using UnityEngine;

public class MomPickUp : MonoBehaviour
{
    public GameObject destructionObject;
    public Transform momMainPoint;
    public Rigidbody[] rigidBodies;

    public void SelfDestruction()
    {
        BodiesStandby();
        if (destructionObject != null) destructionObject.SetActive(true);
        gameObject.SetActive(false);
    }

    public void BodiesStandby()
    {
        if (rigidBodies == null) return;
        foreach (var rb in rigidBodies)
        {
            if (rb == null) continue;
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}
