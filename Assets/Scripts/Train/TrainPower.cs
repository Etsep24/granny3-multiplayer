using UnityEngine;

public class TrainPower : MonoBehaviour
{
    public EscapeRouteChecks ERC;
    public GameObject ElectricitySpark;

    private void Update()
    {
        if (ERC != null && ElectricitySpark != null)
        {
            bool powered = ERC.FlippedSwitch1 && ERC.FlippedSwitch2 && ERC.FlippedSwitch3;
            if (ElectricitySpark.activeSelf != powered)
                ElectricitySpark.SetActive(powered);
        }
    }
}
