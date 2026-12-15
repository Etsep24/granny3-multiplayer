using System.Collections;
using UnityEngine;

public class ItemSetAsChild : MonoBehaviour
{
    public bool PlacedItemIn;
    public bool AnimationLater;
    public Animation Anim;
    public AnimationClip CloseDoor;
    public bool offSomeSpecifics;

    private void Start()
    {
    }

    private void Update()
    {
    }

    private IEnumerator SetItOff()
    {
        yield return new WaitForSeconds(0.5f);
        if (AnimationLater && Anim != null && CloseDoor != null)
            Anim.Play(CloseDoor.name);
        if (offSomeSpecifics)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (PlacedItemIn || other.CompareTag("Player")) return;
        if (other.attachedRigidbody != null)
        {
            other.transform.SetParent(transform);
            PlacedItemIn = true;
            StartCoroutine(SetItOff());
        }
    }
}
