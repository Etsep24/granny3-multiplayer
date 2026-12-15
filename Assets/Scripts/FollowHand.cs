using UnityEngine;

public class FollowHand : MonoBehaviour
{
    private Vector3 OffSet;
    public GameObject Head;
    public float RotateSpeed = 12f;

    private void Start()
    {
        if (Head != null)
            OffSet = transform.position - Head.transform.position;
    }

    private void LateUpdate()
    {
        if (Head == null) return;
        transform.position = Head.transform.position + OffSet;
        transform.rotation = Quaternion.Slerp(transform.rotation, Head.transform.rotation, Time.deltaTime * RotateSpeed);
    }
}
