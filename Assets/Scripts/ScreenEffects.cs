using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Granny3OSP.UI;

public class ScreenEffects : MonoBehaviour
{
    public bool Hurt;
    public float Blood;
    public float SpeedFadeUp = 5f;
    public float SpeedFadeDown = 1.5f;
    public VolumeProfile Profile;
    public bool NormalSee;
    public float SpeedGo = 2f;
    public float SpeedAppear = 4f;
    public float Scare1 = 0.1f;
    public float Scare2 = 0.25f;
    public float Max1 = 0.6f;
    public float Max2 = 0.85f;
    public float grainValue;
    public float speedGainGrain = 1.5f;
    public float speedLoseGrain = 1f;
    public AI_Slender SlenderAI;
    public Animation Camera;
    public GameObject Player;

    private ChromaticAberration _ca;
    private Vignette _vignette;
    private DepthOfField _dof;
    private FilmGrain _grain;
    private MotionBlur _mb;
    private ColorAdjustments _colorAdj;
    private Bloom _bloom;

    private float _chaseIntensity;

    private void Start()
    {
        if (Profile == null)
        {
            var vol = FindFirstObjectByType<Volume>();
            if (vol != null) Profile = vol.profile;
        }

        if (Profile != null)
        {
            Profile.TryGet(out _ca);
            Profile.TryGet(out _vignette);
            Profile.TryGet(out _dof);
            Profile.TryGet(out _grain);
            Profile.TryGet(out _mb);
            Profile.TryGet(out _colorAdj);
            Profile.TryGet(out _bloom);

            bool cg = GameSettingsKeys.GetBool(GameSettingsKeys.EffectColorGrading, true);
            bool mb = GameSettingsKeys.GetBool(GameSettingsKeys.EffectMotionBlur, false);
            bool dof = GameSettingsKeys.GetBool(GameSettingsKeys.EffectDepthOfField, false);
            bool bloom = GameSettingsKeys.GetBool(GameSettingsKeys.EffectBloom, false);

            if (_colorAdj != null) _colorAdj.active = cg;
            if (_mb != null) _mb.active = mb;
            if (_dof != null) _dof.active = dof;
            if (_bloom != null) _bloom.active = bloom;
        }
    }

    private void Update()
    {
        if (Hurt)
            Blood = Mathf.MoveTowards(Blood, 1f, Time.deltaTime * SpeedFadeUp);
        else
            Blood = Mathf.MoveTowards(Blood, 0f, Time.deltaTime * SpeedFadeDown);

        GameHUDController.Instance?.SetBloodScreenAlpha(Blood);

        bool chaseEffectOn = GameSettingsKeys.GetBool(GameSettingsKeys.EffectChase, true);
        float targetChase = (NormalSee && chaseEffectOn) ? 1f : 0f;
        float rate = targetChase > _chaseIntensity ? SpeedAppear : SpeedGo;
        _chaseIntensity = Mathf.MoveTowards(_chaseIntensity, targetChase, Time.deltaTime * Mathf.Max(0.5f, rate));

        if (_ca != null)
        {
            _ca.active = chaseEffectOn && _chaseIntensity > 0.01f;
            _ca.intensity.value = Mathf.Lerp(0f, Max2, _chaseIntensity);
        }
        if (_vignette != null)
        {
            _vignette.active = _chaseIntensity > 0.01f || Blood > 0.01f;
            _vignette.intensity.value = Mathf.Max(_chaseIntensity * 0.45f, Blood * 0.4f);
        }
        if (_grain != null)
        {
            _grain.active = true;
            _grain.intensity.value = Mathf.Clamp01(0.18f + grainValue);
        }
    }

    public void ClearBloodImmediate()
    {
        Hurt = false;
        Blood = 0f;
        GameHUDController.Instance?.SetBloodScreenAlpha(0f);
    }

    public void HurtPlayer()
    {
        StartCoroutine(HurtPlayerS());
    }

    private IEnumerator HurtPlayerS()
    {
        Hurt = true;
        if (Camera != null && Camera.clip != null) Camera.Play();
        yield return new WaitForSeconds(0.45f);
        Hurt = false;
    }
}
