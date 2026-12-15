using UnityEngine;

public class CanvasScaleModify : MonoBehaviour
{
    public float ultrawideAspect = 2.0f;

    private void Awake()
    {
        // Scaling is handled natively by UI Toolkit PanelSettings (ScaleWithScreenSize 1920x1080).
    }
}
