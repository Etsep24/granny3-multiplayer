using System.Collections;
using UnityEngine;

public class Freeze_Grandpa : MonoBehaviour
{
    public GameObject[] Parts;
    public GameObject BodyOriginal;
    public GameObject ParentOfIt;
    public AudioClip FrostBreak;
    public bool Broke;
    public float TimerGone = 8f;
    public GameObject EC;
    public GameObject Shotgun;
    public GameObject ImpactB;
    public GameObject Head;
    public GameObject armItem;

    private void Start()
    {
        StartCoroutine(KillAll());
    }

    private IEnumerator KillAll()
    {
        yield return new WaitForSeconds(Mathf.Max(2f, TimerGone));
        DestructionRagdolls();
    }

    public void DestructionRagdolls()
    {
        if (Broke) return;
        Broke = true;
        if (ImpactB != null) ImpactB.SetActive(true);
        if (FrostBreak != null) AudioSource.PlayClipAtPoint(FrostBreak, transform.position);
        if (BodyOriginal != null) BodyOriginal.SetActive(false);

        if (Parts != null)
        {
            foreach (var part in Parts)
            {
                if (part == null) continue;
                part.SetActive(true);
                var rb = part.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.AddExplosionForce(180f, transform.position, 4f);
                }
            }
        }

        if (ParentOfIt != null) ParentOfIt.SetActive(false);
        else gameObject.SetActive(false);
    }
}
