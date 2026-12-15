using UnityEngine;

public class ShotgunHandSounds : MonoBehaviour
{
    public AudioClip Reload;
    public AudioClip Load;
    public AudioClip Shoot;
    public GameObject Casing;
    public Transform CasingShot;
    public float ForceShoot = 3f;

    private AudioSource _audio;

    private void Awake()
    {
        _audio = GetComponent<AudioSource>();
    }

    public void ReloadSound()
    {
        if (_audio != null && Reload != null) _audio.PlayOneShot(Reload);
    }

    public void LoadSound()
    {
        if (_audio != null && Load != null) _audio.PlayOneShot(Load);
    }

    public void ShootSound()
    {
        if (_audio != null && Shoot != null) _audio.PlayOneShot(Shoot);
    }

    public void CasingShell()
    {
        if (Casing == null || CasingShot == null) return;
        GameObject shell = Instantiate(Casing, CasingShot.position, CasingShot.rotation);
        var rb = shell.GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(CasingShot.right * ForceShoot, ForceMode.Impulse);
    }
}
