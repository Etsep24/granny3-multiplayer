using UnityEngine;

public class Camera_FovSave : MonoBehaviour
{
    private void Start()
    {
        var cam = GetComponent<Camera>();
        if (cam != null)
            cam.fieldOfView = GameSettingsKeys.GetFovDegrees();
    }
}
