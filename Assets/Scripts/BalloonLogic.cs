using UnityEngine;

public class BalloonLogic : MonoBehaviour
{
    public PlayerStatus PS;
    public MobileFPS FPS;
    public Transform temporaryParentPlayerBalloon;
    public Transform exteriorPositionTeleport;
    public GameObject deterioratedBalloon;
    public Transform playerStuff;
    public GameObject flameThrowerTop;
    public GameObject gasSFX;
    public GameObject valveGas;
    public bool valveGasOn;
    public bool insideBalloon;
    public BoxCollider fieryCollision;
    public GameObject fireGas;
    public GameObject propaneTank;
    public SkinnedMeshRenderer b1;
    public SkinnedMeshRenderer b2;
    public int blendInt;
    public float inflateSpeedBalloon = 35f;
    public float timerInflateOff;
    public GameObject ballonPart1;
    public GameObject ballonPart2;
    public bool floating;
    public Escapes E;
    public AI_Granny AI1;
    public AI_Grandpa AI2;

    private float _inflateProgress;

    private void Start()
    {
        foreach (var col in GetComponentsInChildren<BoxCollider>(true))
        {
            if (col.gameObject.name == "HotAirBalloonTrigger")
            {
                var trigger = col.gameObject.GetComponent<HotAirBalloonEnterZone>() ??
                              col.gameObject.AddComponent<HotAirBalloonEnterZone>();
                trigger.owner = this;
            }
        }
    }

    private void Update()
    {
        SyncRouteChecks();

        if (valveGasOn && !floating)
        {
            if (flameThrowerTop != null && !flameThrowerTop.activeSelf) flameThrowerTop.SetActive(true);
            if (gasSFX != null && !gasSFX.activeSelf) gasSFX.SetActive(true);
            if (fireGas != null && !fireGas.activeSelf) fireGas.SetActive(true);

            _inflateProgress = Mathf.MoveTowards(_inflateProgress, 100f, Time.deltaTime * inflateSpeedBalloon);
            if (b1 != null && b1.sharedMesh != null && b1.sharedMesh.blendShapeCount > blendInt)
                b1.SetBlendShapeWeight(blendInt, _inflateProgress);
            if (b2 != null && b2.sharedMesh != null && b2.sharedMesh.blendShapeCount > blendInt)
                b2.SetBlendShapeWeight(blendInt, _inflateProgress);

            if (_inflateProgress >= 100f && insideBalloon)
            {
                floating = true;
                E?.EscapeBalloon();
            }
        }
    }

    private void SyncRouteChecks()
    {
        if (E == null || E.ERC == null) return;
        bool part1Ready = ballonPart1 != null && ballonPart1.activeInHierarchy;
        bool part2Ready = ballonPart2 != null && ballonPart2.activeInHierarchy;
        if (part1Ready && part2Ready)
            E.ERC.maximizedBalloon = true;
        if (valveGas != null && valveGas.activeInHierarchy)
            E.ERC.valveKnobPlaced = true;
        if (propaneTank != null && propaneTank.activeInHierarchy)
            E.ERC.propaneTankPlaced = true;
    }

    public void SetPlayerInsideBasket(bool inside)
    {
        insideBalloon = inside;
        if (inside && valveGasOn)
            BalloonContainPlayer();
    }

    public void TurnOnBurner(PickRay pickRay = null)
    {
        SyncRouteChecks();
        if (E == null || E.ERC == null || !E.ERC.ballonAvailable)
        {
            pickRay?.TimedTextInitiate("I need more parts assembled before I turn on the gas");
            return;
        }
        valveGasOn = true;
        if (deterioratedBalloon != null) deterioratedBalloon.SetActive(false);
        if (ballonPart1 != null) ballonPart1.SetActive(true);
        if (ballonPart2 != null) ballonPart2.SetActive(true);
        if (insideBalloon)
            BalloonContainPlayer();
    }

    public void BalloonContainPlayer()
    {
        insideBalloon = true;
        if (playerStuff != null && temporaryParentPlayerBalloon != null)
            playerStuff.SetParent(temporaryParentPlayerBalloon);
    }

    public void EnterHotAirBalloon()
    {
        if (E == null || E.ERC == null || !E.ERC.ballonAvailable) return;
        valveGasOn = true;
        BalloonContainPlayer();
        if (deterioratedBalloon != null) deterioratedBalloon.SetActive(false);
        if (ballonPart1 != null) ballonPart1.SetActive(true);
        if (ballonPart2 != null) ballonPart2.SetActive(true);
    }

    public void TryPlaceFromInventory(Inventory inv, PickRay pickRay)
    {
        if (inv == null || E == null || E.ERC == null) return;
        if (inv.IsHolding("BalloonPack1") || inv.IsHolding("BalloonPack2") || inv.IsHolding("BalloonPack3"))
        {
            inv.ConsumeHeldItem();
            E.ERC.SetMaxBalloon();
            if (deterioratedBalloon != null) deterioratedBalloon.SetActive(false);
            if (ballonPart1 != null) ballonPart1.SetActive(true);
            if (ballonPart2 != null) ballonPart2.SetActive(true);
        }
        else if (inv.IsHolding("Valve"))
        {
            inv.ConsumeHeldItem();
            E.ERC.PutValveOn();
            if (valveGas != null) valveGas.SetActive(true);
        }
        else if (inv.IsHolding("PropaneTank"))
        {
            inv.ConsumeHeldItem();
            E.ERC.propaneTankPlaced = true;
            if (propaneTank != null) propaneTank.SetActive(true);
        }
        else
        {
            pickRay?.TimedTextInitiate("I need more parts assembled before I turn on the gas");
        }
    }
}

public class HotAirBalloonEnterZone : MonoBehaviour
{
    public BalloonLogic owner;

    private void OnTriggerEnter(Collider other)
    {
        if (owner != null && other.CompareTag("Player"))
            owner.SetPlayerInsideBasket(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (owner != null && other.CompareTag("Player") && !owner.floating)
            owner.SetPlayerInsideBasket(false);
    }
}
