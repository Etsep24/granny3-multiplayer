using UnityEngine;

public class AttachToConstrainedParent : MonoBehaviour
{
    public Transform parent;
    public bool forceIt;
    public Vector3 localPos;
    public bool attached;

    private void Start()
    {
        if (attached && parent != null)
            localPos = parent.InverseTransformPoint(transform.position);
    }

    private void LateUpdate()
    {
        if ((attached || forceIt) && parent != null)
            transform.position = parent.TransformPoint(localPos);
    }
}
