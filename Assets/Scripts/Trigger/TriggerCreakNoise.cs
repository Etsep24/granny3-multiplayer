using System.Collections;
using UnityEngine;

public class TriggerCreakNoise : MonoBehaviour
{
    public bool CanCreak = true;
    public GameObject NoiseObj;
    public float Number = 4f;

    private void OnTriggerEnter(Collider other)
    {
        if (!CanCreak || !other.CompareTag("Player")) return;
        var crouch = other.GetComponent<CrouchHolder>() ?? other.GetComponentInParent<CrouchHolder>();
        if (crouch != null && crouch.IsCrouched) return;

        CanCreak = false;
        SoundTrigger.SpawnNoise(NoiseObj, transform.position, Quaternion.identity);
        var src = GetComponent<AudioSource>();
        if (src != null) src.Play();
        StartCoroutine(WaitForNextCreak());
    }

    private IEnumerator WaitForNextCreak()
    {
        yield return new WaitForSeconds(Mathf.Max(1f, Number));
        CanCreak = true;
    }
}
