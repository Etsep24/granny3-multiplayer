using System.Collections;
using UnityEngine;

public class MelonContainItem : MonoBehaviour
{
    public bool PlacedItemIn;
    public Transform MelonDropPoint;
    public Transform SafeKey;
    public Transform Coin;
    public Transform PDKey;
    public Transform WPKey;
    public Transform ShedKey;
    public Transform TrainKey;
    public Transform Valve;

    private bool _opened;
    private GameObject _containedItem;

    private void Start()
    {
    }

    private void Update()
    {
    }

    public void OpenMelon()
    {
        if (_opened) return;
        _opened = true;

        if (_containedItem != null && MelonDropPoint != null)
        {
            _containedItem.transform.SetParent(null);
            _containedItem.transform.position = MelonDropPoint.position;
            _containedItem.SetActive(true);
            if (_containedItem.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = false;
                rb.linearVelocity = Vector3.zero;
            }
            if (_containedItem.TryGetComponent<Collider>(out var col))
                col.enabled = true;
        }
        else
        {
            Transform[] candidates = { SafeKey, Coin, PDKey, WPKey, ShedKey, TrainKey, Valve };
            foreach (var t in candidates)
            {
                if (t != null && MelonDropPoint != null && Vector3.Distance(t.position, MelonDropPoint.position) < 1.5f)
                {
                    t.position = MelonDropPoint.position;
                    t.gameObject.SetActive(true);
                    if (t.TryGetComponent<Rigidbody>(out var rb)) rb.isKinematic = false;
                    if (t.TryGetComponent<Collider>(out var col)) col.enabled = true;
                    break;
                }
            }
        }

        gameObject.SetActive(false);
    }

    private IEnumerator StopPlacedItemLogic()
    {
        yield return new WaitForSeconds(0.5f);
        if (TryGetComponent<Collider>(out var col))
            col.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (PlacedItemIn || _opened || other == null || other.CompareTag("Player")) return;
        if (other.attachedRigidbody != null || other.GetComponent<ItemSeedData>() != null)
        {
            PlacedItemIn = true;
            _containedItem = other.gameObject;
            if (MelonDropPoint != null)
            {
                other.transform.position = MelonDropPoint.position;
                other.transform.SetParent(MelonDropPoint);
            }
            if (other.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
            if (other.TryGetComponent<Collider>(out var col))
                col.enabled = false;
            StartCoroutine(StopPlacedItemLogic());
        }
    }
}
