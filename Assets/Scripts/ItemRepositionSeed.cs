using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemRepositionSeed : MonoBehaviour
{
    public bool RepositionedItem;

    [Header("Items")]
    public Transform GateFuse;
    public Transform ShedKey;
    public Transform GenCable;
    public Transform BridgeCrank;
    public Transform Coin;
    public Transform ElecSwitch;
    public Transform Accelerator;
    public Transform TrainKey;
    public Transform Firewood;
    public Transform Matches;
    public Transform Coconut;
    public Transform PDKey;
    public Transform Plank;
    public Transform Teddy;
    public Transform WPKey;
    public Transform SafeKey;
    public Transform Valve;
    public Transform Propane;
    public Transform BalloonPart1;
    public Transform BalloonPart2;
    public Transform BalloonPart3;
    public Transform Book;
    public Transform Castle;
    public Transform Handwheel;
    public Transform IntenseCoin;
    public Transform Painting;
    public Transform SecurityRelay;
    public Transform SubLever;
    public bool Rigid;

    public Dictionary<string, (Transform item, string spotName)> itemMap;

    public void Awake()
    {
        itemMap = new Dictionary<string, (Transform, string)>
        {
            { "GateFuse", (GateFuse, "SpotReposition_GateFuse") },
            { "ShedKey", (ShedKey, "SpotReposition_ShedKey") },
            { "GenCable", (GenCable, "SpotReposition_Cable") },
            { "BridgeCrank", (BridgeCrank, "SpotReposition_BridgeCrank") },
            { "Coin", (Coin, "SpotReposition_Coin") },
            { "ElecSwitch", (ElecSwitch, "SpotReposition_ElecSwitch") },
            { "Accelerator", (Accelerator, "SpotReposition_Accelerator") },
            { "TrainKey", (TrainKey, "SpotReposition_TrainKey") },
            { "Firewood", (Firewood, "SpotReposition_Firewood") },
            { "Matches", (Matches, "SpotReposition_Matches") },
            { "Coconut", (Coconut, "SpotReposition_Coconut") },
            { "PDKey", (PDKey, "SpotReposition_PDKey") },
            { "Plank", (Plank, "SpotReposition_Plank") },
            { "Teddy", (Teddy, "SpotReposition_Teddy") },
            { "WPKey", (WPKey, "SpotReposition_WPKey") },
            { "SafeKey", (SafeKey, "SpotReposition_SafeKey") },
            { "Valve", (Valve, "SpotReposition_Valve") },
            { "Propane", (Propane, "SpotReposition_PropaneTank") },
            { "BalloonPart1", (BalloonPart1, "SpotReposition_BalloonPack") },
            { "BalloonPart2", (BalloonPart2, "SpotReposition_BalloonPack") },
            { "BalloonPart3", (BalloonPart3, "SpotReposition_BalloonPack") },
            { "Book", (Book, "SpotReposition_Book") },
            { "Castle", (Castle, "SpotReposition_CastleFig") },
            { "Handwheel", (Handwheel, "SpotReposition_Handwheel") },
            { "IntenseCoin", (IntenseCoin, "SpotReposition_IntenseCoin") },
            { "Painting", (Painting, "SpotReposition_Painting") },
            { "SecurityRelay", (SecurityRelay, "SpotReposition_Relay") },
            { "SubLever", (SubLever, "SpotReposition_SubLever") }
        };
    }

    private IEnumerator Start()
    {
        yield return null;
        RepositionedItem = false;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (RepositionedItem || itemMap == null || other == null) return;
        foreach (var kvp in itemMap)
        {
            if (kvp.Value.item != null && other.transform == kvp.Value.item)
            {
                Transform spot = FindChildByName(transform, kvp.Value.spotName);
                if (spot != null)
                {
                    other.transform.position = spot.position;
                    other.transform.rotation = spot.rotation;
                    if (Rigid && other.TryGetComponent<Rigidbody>(out var rb))
                        rb.isKinematic = true;
                    RepositionedItem = true;
                }
                break;
            }
        }
    }

    public Transform FindChildByName(Transform parent, string name)
    {
        if (parent == null) return null;
        if (parent.name == name) return parent;
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform res = FindChildByName(parent.GetChild(i), name);
            if (res != null) return res;
        }
        return null;
    }
}
