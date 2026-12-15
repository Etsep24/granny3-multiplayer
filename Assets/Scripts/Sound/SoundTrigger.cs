using UnityEngine;

public class SoundTrigger : MonoBehaviour
{
    [Header("Components")]
    public AudioClip[] Sounds;
    public AudioClip Water;
    public GameObject NoiseOBJ_Granny;
    public GameObject NoiseOBJ_Grandpa;
    public GameObject SpawnBack;
    public GameObject SpawnBackSewer;

    [Header("Values")]
    public bool OnlyOnce;
    public float TimesDropped;
    public bool CanWater;
    public bool Stopped;
    public bool AlertsGrandpa;
    public bool DestroyOnSound;
    public bool WaterDes;
    public bool HouseMaterial;
    public bool canTeleportPoint;

    private AudioSource _audio;
    private float _cooldown;

    private void OnEnable()
    {
        if (_audio == null) _audio = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (_audio == null) _audio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (_cooldown > 0f) _cooldown -= Time.deltaTime;
    }

    public static GameObject SpawnNoise(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        GameObject clone = Instantiate(prefab, position, rotation);
        if (clone != null && !clone.activeSelf)
            clone.SetActive(true);
        return clone;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Stopped || _cooldown > 0f || Time.timeSinceLevelLoad < 0.5f) return;
        if (other.CompareTag("Player") || other.CompareTag("Enemy")) return;
        if (other.GetComponentInParent<AI_Granny>() != null || other.GetComponentInParent<AI_Grandpa>() != null) return;

        if (other.CompareTag("water") && CanWater)
        {
            _cooldown = 1f;
            if (Water != null) AudioSource.PlayClipAtPoint(Water, transform.position);
            if (canTeleportPoint && SpawnBackSewer != null) transform.position = SpawnBackSewer.transform.position;
            if (WaterDes) Destroy(gameObject);
            return;
        }

        if (HouseMaterial || other.CompareTag("floor") || !other.isTrigger)
        {
            if (OnlyOnce && TimesDropped >= 1f) return;
            TimesDropped += 1f;
            _cooldown = 0.75f;
            PlayRandomSound();

            SpawnNoise(NoiseOBJ_Granny, transform.position, Quaternion.identity);
            if (AlertsGrandpa)
                SpawnNoise(NoiseOBJ_Grandpa, transform.position, Quaternion.identity);
            if (DestroyOnSound) Destroy(gameObject, 0.2f);
        }
    }

    public void PlayRandomSound()
    {
        if (Sounds == null || Sounds.Length == 0) return;
        if (_audio == null) _audio = GetComponent<AudioSource>();
        AudioClip c = Sounds[Random.Range(0, Sounds.Length)];
        if (c == null) return;
        if (_audio != null)
        {
            if (_audio.volume <= 0f) _audio.volume = 1f;
            _audio.PlayOneShot(c);
        }
        else
        {
            AudioSource.PlayClipAtPoint(c, transform.position);
        }
    }
}
