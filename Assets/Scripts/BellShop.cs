using UnityEngine;

public class BellShop : MonoBehaviour
{
    public new AudioSource audio;
    public AudioClip bellNoise;
    public GameObject noisyObj;
    public Animation animBell;

    private float _cooldown;

    private void Start()
    {
        if (audio == null) audio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (_cooldown > 0f) _cooldown -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_cooldown > 0f) return;
        if (other.CompareTag("Player") || other.attachedRigidbody != null)
        {
            _cooldown = 1.5f;
            if (audio != null && bellNoise != null) audio.PlayOneShot(bellNoise);
            if (animBell != null) animBell.Play();
            if (noisyObj != null) Instantiate(noisyObj, transform.position, Quaternion.identity);
        }
    }
}
