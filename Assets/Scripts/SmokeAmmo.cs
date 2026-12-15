using System.Collections;
using UnityEngine;

public class SmokeAmmo : MonoBehaviour
{
    public Rigidbody rigid;
    public ParticleSystem e;
    public bool canGoOff = true;

    private IEnumerator Start()
    {
        if (rigid == null) rigid = GetComponent<Rigidbody>();
        yield return new WaitForSeconds(0.25f);
        if (canGoOff && e != null) e.Play();
    }

    private void Update()
    {
    }
}
