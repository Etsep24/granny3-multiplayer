using UnityEngine;

public class NMMonsterAnim : MonoBehaviour
{
    public new AudioSource audio;
    public AudioClip[] walkSounds;
    public ParticleSystem powerfulBlast;
    public Transform blastGenerate;
    public GameObject noisyGranny;
    public GameObject noisyGrandpa;
    public FallingHolder FH;
    public PlayerStatus PS;
    public bool blasting;

    private float _damageCooldown;

    private void Start()
    {
        blasting = false;
    }

    private void Update()
    {
        if (_damageCooldown > 0f)
            _damageCooldown -= Time.deltaTime;
    }

    public void RandomStep()
    {
        if (audio != null && walkSounds != null && walkSounds.Length > 0)
        {
            AudioClip clip = walkSounds[Random.Range(0, walkSounds.Length)];
            if (clip != null) audio.PlayOneShot(clip);
        }
    }

    public void StartStopBlast(int i)
    {
        blasting = i != 0;
        if (blasting && powerfulBlast != null)
        {
            if (blastGenerate != null)
                powerfulBlast.transform.position = blastGenerate.position;
            powerfulBlast.Play();
        }
        else if (!blasting && powerfulBlast != null)
        {
            powerfulBlast.Stop();
        }
    }

    public void FogAppearance()
    {
        if (noisyGranny != null)
            Instantiate(noisyGranny, transform.position, Quaternion.identity);
        if (noisyGrandpa != null)
            Instantiate(noisyGrandpa, transform.position, Quaternion.identity);
    }

    public void BlastStatus(int i)
    {
        StartStopBlast(i);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!blasting || _damageCooldown > 0f) return;
        if (other.CompareTag("Player"))
        {
            _damageCooldown = 1.5f;
            PS?.NormalDeath(false);
        }
    }
}
