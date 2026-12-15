using UnityEngine;

public class HidingCamera : MonoBehaviour
{
    public float cameraRotationSpeed = 2f;
    public Transform playerCamera;
    private float rotationY;
    public float XReser;
    public float YReser;
    public float ZReser;
    public PlayerStatus Status;
    public GameObject Granny;
    public GameObject Grandpa;

    private void OnEnable()
    {
        ResetRotation();
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        float sens = PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, cameraRotationSpeed);
        rotationY = Mathf.Clamp(rotationY + Input.GetAxis("Mouse X") * sens, -35f, 35f);
        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(XReser, YReser + rotationY, ZReser);
    }

    private void ResetRotation()
    {
        rotationY = 0f;
        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(XReser, YReser, ZReser);
    }
}
