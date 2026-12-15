using UnityEngine;

public class LightChangingStatus : MonoBehaviour
{
    public new Light light;
    public Color newColorToSwitch = Color.green;

    public void ColorSwitchLight()
    {
        if (light == null) light = GetComponent<Light>();
        if (light != null) light.color = newColorToSwitch;
    }
}
