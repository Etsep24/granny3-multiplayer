using UnityEngine;

public class ShakeReset : MonoBehaviour
{
    private Vector3 _initialPos;
    private Quaternion _initialRot;

    private void Start()
    {
        _initialPos = transform.localPosition;
        _initialRot = transform.localRotation;
    }

    private void Update()
    {
    }

    public void ResetLogic()
    {
        transform.localPosition = _initialPos;
        transform.localRotation = _initialRot;
    }
}
