using System.Collections;
using UnityEngine;

public class ContainSlendrinaItem : MonoBehaviour
{
    public bool PlacedItemIn;
    public Transform slendrinaItemContainer;

    private void Start()
    {
    }

    private void Update()
    {
    }

    private IEnumerator StopPlacedItemLogic()
    {
        yield return new WaitForSeconds(0.5f);
        PlacedItemIn = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (PlacedItemIn || other.CompareTag("Player")) return;
        if (other.attachedRigidbody != null && slendrinaItemContainer != null)
        {
            PlacedItemIn = true;
            other.transform.position = slendrinaItemContainer.position;
            other.attachedRigidbody.linearVelocity = Vector3.zero;
            StartCoroutine(StopPlacedItemLogic());
        }
    }
}
