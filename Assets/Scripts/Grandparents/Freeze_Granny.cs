using System.Collections;
using UnityEngine;

public class Freeze_Granny : MonoBehaviour
{
    public GameObject[] Parts;
    public GameObject ParentOfIt;
    public AudioClip FrostBreak;
    public bool Broke;
    public float TimerGone = 8f;
    public GameObject ImpactB;
    public MeshCollider CollTop;
    public GameObject EC;
    public GameObject bat;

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
        if (CollTop != null) CollTop.enabled = false;
        if (ImpactB != null) ImpactB.SetActive(true);
        if (FrostBreak != null) AudioSource.PlayClipAtPoint(FrostBreak, transform.position);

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
