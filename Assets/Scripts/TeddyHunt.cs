using UnityEngine;

public class TeddyHunt : MonoBehaviour
{
    public AudioSource audioSource;
    public bool fading;
    public float fadeSpeed = 1.2f;
    public bool SupposedToFade;
    public bool NeedPlay;
    public float TimerGone;
    public bool AlreadyHunted;
    public GameObject TeddyH;
    public bool AlwaysAngry1;
    public bool AlwaysAngry2;
    public Renderer GrannyEyeM;
    public Renderer GrandpaEyeM;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public Color GrannyEyesNormal = Color.white;
    public Color GrannyEyesAngry = Color.red;
    public Color GrandpaEyesNormal = Color.white;
    public Color GrandpaEyesAngry = Color.red;
    public Color GrannyEyesSetDark = Color.black;
    public Color GrandpaEyesSetDark = Color.black;
    public AudioSource soulHunt;
    public PickRay pickRay;

    private bool _started;

    private void Start()
    {
        if (GrannyEyeM != null) GrannyEyesNormal = GrannyEyeM.material.color;
        if (GrandpaEyeM != null) GrandpaEyesNormal = GrandpaEyeM.material.color;
    }

    public void StopAll()
    {
        _started = false;
        NeedPlay = false;
        AlreadyHunted = false;
        AlwaysAngry1 = false;
        AlwaysAngry2 = false;
        SupposedToFade = true;
        fading = true;

        if (Granny != null) Granny.IsAngry = false;
        if (Grandpa != null) Grandpa.IsAngry = false;

        if (GrannyEyeM != null)
        {
            GrannyEyeM.material.color = GrannyEyesNormal;
            GrannyEyeM.material.SetColor("_EmissionColor", GrannyEyesSetDark);
        }
        if (GrandpaEyeM != null)
        {
            GrandpaEyeM.material.color = GrandpaEyesNormal;
            GrandpaEyeM.material.SetColor("_EmissionColor", GrandpaEyesSetDark);
        }
    }

    public void StopEnding()
    {
        StopAll();
        if (audioSource != null) audioSource.Stop();
        if (soulHunt != null) soulHunt.Stop();
    }

    private void Update()
    {
        if (Paused.IsPaused) return;

        if (NeedPlay && !_started)
        {
            _started = true;
            fading = false;
            SupposedToFade = false;
            AlwaysAngry1 = true;
            AlwaysAngry2 = true;

            if (audioSource != null && !audioSource.isPlaying)
                audioSource.Play();
            if (soulHunt != null && !soulHunt.isPlaying)
                soulHunt.Play();

            if (GrannyEyeM != null)
            {
                GrannyEyeM.material.color = GrannyEyesAngry;
                GrannyEyeM.material.SetColor("_EmissionColor", GrannyEyesAngry * 2f);
            }
            if (GrandpaEyeM != null)
            {
                GrandpaEyeM.material.color = GrandpaEyesAngry;
                GrandpaEyeM.material.SetColor("_EmissionColor", GrandpaEyesAngry * 2f);
            }
        }

        if (AlwaysAngry1 && Granny != null && Granny.Player != null)
        {
            Granny.IsAngry = true;
            Granny.IsChasing = true;
            Granny.CurrentTarget = Granny.Player.position;
        }
        if (AlwaysAngry2 && Grandpa != null && Grandpa.Player != null)
        {
            Grandpa.IsAngry = true;
            Grandpa.IsChasing = true;
            Grandpa.CurrentTarget = Grandpa.Player.position;
        }

        if (fading && audioSource != null)
        {
            audioSource.volume = Mathf.MoveTowards(audioSource.volume, 0f, Time.deltaTime * fadeSpeed);
            if (audioSource.volume <= 0.001f)
            {
                audioSource.Stop();
                fading = false;
                _started = false;
            }
        }
    }
}
