using System.Collections;
using UnityEngine;

public class RagdollPL : MonoBehaviour
{
    public AudioClip[] Sounds;
    public AudioClip[] GrassFalls;
    public AudioClip Water;
    public bool OnlyOnce;
    public float TimesDropped;
    public bool CanWater;
    public bool Stopped;
    public bool DestroyOnSound;
    public bool WaterDes;
    public bool LookCamVal;
    public GameObject CameraPlayer;
    public GameObject ManagerPL;
    public GameObject RagdollParent;
    public Vector3 ImpactDirection;
    public Rigidbody NeckRigidbody;
    public Rigidbody MainBodyRigidbody;
    public float NeckDrag;
    public float DownDrag;
    public float GrannyForce = 5f;
    public float GrandpaForce = 5f;
    public float NormalForce = 3f;
    public float HowManyBumps;
    public float MaxBumps = 3f;
    public float NeckBounceForce;
    public float BodyBounceForce;
    public Transform InitialPositionCam;
    public float CamMoveDuration = 0.5f;
    public Transform RagdollTransform;
    public GameObject ElectricSparkles;

    private AudioSource _audio;

    private void Start()
    {
        _audio = GetComponent<AudioSource>();
        ImpactBodyFloor();
        StartCoroutine(DestroyTimer());
    }

    public void LookAt(Transform target)
    {
        if (CameraPlayer != null && target != null)
            CameraPlayer.transform.LookAt(target);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Stopped) return;
        if (other.CompareTag("water"))
        {
            if (_audio != null && Water != null) _audio.PlayOneShot(Water);
            Stopped = true;
            return;
        }
        PlayRandomSound();
    }

    private IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(6f);
        Destroy(gameObject);
    }

    public void PlayRandomSound()
    {
        if (_audio == null || Sounds == null || Sounds.Length == 0) return;
        AudioClip clip = Sounds[Random.Range(0, Sounds.Length)];
        if (clip != null) _audio.PlayOneShot(clip);
    }

    public void ImpactBodyFloor()
    {
        if (MainBodyRigidbody != null)
            MainBodyRigidbody.AddForce(ImpactDirection * NormalForce, ForceMode.Impulse);
    }

    private IEnumerator MoveCamToInitial()
    {
        yield return new WaitForSeconds(CamMoveDuration);
    }
}
