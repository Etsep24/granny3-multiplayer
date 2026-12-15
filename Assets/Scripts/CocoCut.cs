using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CocoCut : MonoBehaviour
{
    public GameObject Coco;
    public GameObject DeadCoco;
    public GameObject mom;
    public GameObject neckPiece;
    public GameObject bloodNeck;
    public GameObject headBlood;
    public Rigidbody headRigid;
    public GameObject bloodEffect;
    public GameObject[] momPieces;
    public bool momSliced;
    public Transform itemPoint;
    public GameObject subKey;
    public GameObject Noice;
    public GameObject CutArea;

    private void Start()
    {
        if (DeadCoco != null) DeadCoco.SetActive(false);
    }

    private void Update()
    {
    }

    public void UseGuillotine()
    {
        if (CutArea != null) CutArea.SetActive(true);
        if (DeadCoco != null) DeadCoco.SetActive(true);
        if (Coco != null) Coco.SetActive(false);
        if (subKey != null) subKey.SetActive(true);
        SoundTrigger.SpawnNoise(Noice, transform.position, Quaternion.identity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.IndexOf("Coconut", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            other.gameObject.SetActive(false);
            UseGuillotine();
        }
        else if (!momSliced && other.gameObject.name.IndexOf("Mother", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                 (!momSliced && other.gameObject == mom))
        {
            momSliced = true;
            if (neckPiece != null) neckPiece.SetActive(true);
            if (bloodNeck != null) bloodNeck.SetActive(true);
            if (headBlood != null) headBlood.SetActive(true);
            if (bloodEffect != null) bloodEffect.SetActive(true);
            if (headRigid != null) { headRigid.isKinematic = false; headRigid.useGravity = true; }
            if (momPieces != null)
                foreach (var p in momPieces) if (p != null) p.SetActive(true);
            if (subKey != null && itemPoint != null)
            {
                subKey.transform.position = itemPoint.position;
                subKey.SetActive(true);
            }
            SoundTrigger.SpawnNoise(Noice, transform.position, Quaternion.identity);
            StartCoroutine(MomDisappearTimer());
        }
    }

    private IEnumerator MomDisappearTimer()
    {
        List<Renderer> renderersToFade = new List<Renderer>();
        if (mom != null)
            renderersToFade.AddRange(mom.GetComponentsInChildren<Renderer>());

        yield return new WaitForSeconds(2f);
        float duration = 2f;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, elapsedTime / duration);
            foreach (var r in renderersToFade)
            {
                if (r != null && r.material != null)
                {
                    Color c = r.material.color;
                    c.a = a;
                    r.material.color = c;
                }
            }
            yield return null;
        }
        if (mom != null) mom.SetActive(false);
    }
}
