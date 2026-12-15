using System.Collections;
using UnityEngine;

public class RigidItemTrigger : MonoBehaviour
{
    public bool digestedItem;
    public bool sfxOn;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        sfxOn = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!sfxOn || digestedItem || other.CompareTag("Player")) return;
        if (other.attachedRigidbody != null)
        {
            digestedItem = true;
            var src = GetComponent<AudioSource>();
            if (src != null) src.Play();
        }
    }
}
