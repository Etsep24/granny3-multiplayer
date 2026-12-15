using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class BearTrapLogic : MonoBehaviour
{
    public AudioClip PlacedTrap;
    public AudioClip AggroSound;
    public bool Placed;
    public bool TrappedPlayer;
    public Animation Anim;
    public AnimationClip Clip;
    public GameObject RayB;
    public GameObject ScEFF;
    public GameObject Noise;
    public GameObject Player;
    public float RayDistance = 3f;
    public bool PlayerHit;
    public Transform RayCaster;
    public bool ItemCaughtIt;
    public Collider collMain;

    private AudioSource _audio;

    private void Start()
    {
        _audio = GetComponent<AudioSource>();
        if (_audio != null && PlacedTrap != null)
            _audio.PlayOneShot(PlacedTrap);
        if (RayB != null) RayB.SetActive(false);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
    }

    private IEnumerator TimerDes()
    {
        yield return new WaitForSeconds(0.15f);
        if (Noise != null) Noise.SetActive(true);
        if (collMain != null) collMain.enabled = false;
    }

    private IEnumerator TimerDesItem()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (TrappedPlayer || ItemCaughtIt || Paused.IsPaused) return;

        if (other.CompareTag("Player"))
        {
            TrappedPlayer = true;
            PlayerHit = true;
            Player = other.gameObject;

            if (Anim != null && Clip != null)
                Anim.Play(Clip.name);
            else if (Anim != null)
                Anim.Play();

            if (_audio != null && AggroSound != null)
                _audio.PlayOneShot(AggroSound);

            var fps = other.GetComponent<MobileFPS>() ?? other.GetComponentInParent<MobileFPS>();
            if (fps != null) fps.AbleToMove = false;

            if (ScEFF != null)
            {
                var se = ScEFF.GetComponent<ScreenEffects>();
                se?.HurtPlayer();
            }

            if (RayB != null) RayB.SetActive(true);
            GameHUDController.Instance?.SetBearTrapUI(true, 0f);
            StartCoroutine(TimerDes());
        }
        else if (other.attachedRigidbody != null && !other.CompareTag("Enemy"))
        {
            ItemCaughtIt = true;
            if (Anim != null && Clip != null) Anim.Play(Clip.name);
            else if (Anim != null) Anim.Play();
            if (_audio != null && AggroSound != null) _audio.PlayOneShot(AggroSound);
            StartCoroutine(TimerDesItem());
        }
    }

    public void ShootGun()
    {
        TrappedPlayer = false;
        GameHUDController.Instance?.SetBearTrapUI(false, 0f);
        if (Player != null)
        {
            var fps = Player.GetComponent<MobileFPS>() ?? Player.GetComponentInParent<MobileFPS>();
            if (fps != null) fps.AbleToMove = true;
        }
        Destroy(gameObject);
    }
}
