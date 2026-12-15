using UnityEngine;

public class RealtimeChecker : MonoBehaviour
{
    public bool offLightsViaToggle;
    public ParticleSystem ps;

    private void Start()
    {
        bool rtLights = GameSettingsKeys.GetBool(GameSettingsKeys.RealtimeLights, true);
        if (offLightsViaToggle && !rtLights)
        {
            foreach (var l in GetComponentsInChildren<Light>(true))
                l.enabled = false;
        }
        if (ps != null)
        {
            bool fog = GameSettingsKeys.GetBool(GameSettingsKeys.FogEnabled, true);
            if (!fog) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
