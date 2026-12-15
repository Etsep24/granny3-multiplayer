using UnityEngine;

public class EscapeRouteChecks : MonoBehaviour
{
    public bool AllRoutesOpen;

    [Header("Gate Escape")]
    public bool OpenedGate;
    public GameObject variableGate;
    public GameObject variableBridge;

    [Header("Train Escape")]
    public bool PlacedAccelerator;
    public bool PlacedTrainKey;
    public bool FlippedSwitch1;
    public bool FlippedSwitch2;
    public bool FlippedSwitch3;
    public bool TrainAvailable;

    [Header("Hot Air Balloon Escape")]
    public bool maximizedBalloon;
    public bool valveKnobPlaced;
    public bool propaneTankPlaced;
    public bool ballonAvailable;

    [Header("Submarine Escape")]
    public bool submarineReady;

    private void Update()
    {
        TrainAvailable = PlacedAccelerator && PlacedTrainKey && FlippedSwitch1 && FlippedSwitch2 && FlippedSwitch3;
        ballonAvailable = maximizedBalloon && valveKnobPlaced && propaneTankPlaced;
        bool extras = GameSettingsKeys.GetBool(GameSettingsKeys.UnlockExtras, false) &&
                      GameSettingsKeys.GetBool(GameSettingsKeys.ExtrasEnabled, false);
        AllRoutesOpen = OpenedGate && TrainAvailable && (!extras || (ballonAvailable && submarineReady));
    }

    public void SetGateOpened() => OpenedGate = true;
    public void SetAcceleratorOn() => PlacedAccelerator = true;
    public void SetTrainKeyOn() => PlacedTrainKey = true;
    public void SetElecSwitchOn1() => FlippedSwitch1 = true;
    public void SetElecSwitchOn2() => FlippedSwitch2 = true;
    public void SetElecSwitchOn3() => FlippedSwitch3 = true;
    public void SetMaxBalloon() => maximizedBalloon = true;
    public void PutValveOn() => valveKnobPlaced = true;
    public void PutLeverOn() => submarineReady = true;
}
