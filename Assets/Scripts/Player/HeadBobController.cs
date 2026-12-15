using UnityEngine;

[RequireComponent(typeof(Animation))]
public class HeadBobController : MonoBehaviour
{
    [Header("References")]
    public Animation camAnimation;
    public Days days;
    public MobileFPS fps;

    [Header("Day Clips")]
    public AnimationClip day1and2Clip;
    public AnimationClip day3and4Clip;
    public AnimationClip day5Clip;

    [Header("Intensity")]
    [Range(0f, 1f)]
    public float bobAmplitude = 0.35f;

    private Vector3 _baseLocalPosition;
    private Quaternion _baseLocalRotation;
    private AnimationClip _activeClip;
    private float _clipTime;

    private void Awake()
    {
        if (camAnimation == null) camAnimation = GetComponent<Animation>();
        if (fps == null) fps = GetComponentInParent<MobileFPS>();
        if (days == null && fps != null) days = fps.SystemDay;
        _baseLocalPosition = transform.localPosition;
        _baseLocalRotation = transform.localRotation;
    }

    private void OnDisable()
    {
        StopBob();
    }

    private void LateUpdate()
    {
        if (Paused.IsPaused)
            return;

        if (camAnimation != null && camAnimation.isPlaying)
        {
            StopBob();
            return;
        }

        if (!ShouldBob())
        {
            StopBob();
            return;
        }

        AnimationClip clip = GetDayClip();
        if (clip == null)
        {
            StopBob();
            return;
        }

        if (_activeClip == null)
        {
            _baseLocalPosition = transform.localPosition;
            _baseLocalRotation = transform.localRotation;
        }

        if (clip != _activeClip)
        {
            _activeClip = clip;
            _clipTime = 0f;
        }

        _clipTime += Time.deltaTime;
        float length = clip.length > 0.01f ? clip.length : 0.01f;
        if (_clipTime >= length)
            _clipTime %= length;

        clip.SampleAnimation(gameObject, _clipTime);
        transform.localPosition = _baseLocalPosition;

        float amplitude = Mathf.Clamp01(bobAmplitude);
        if (amplitude < 1f)
            transform.localRotation = Quaternion.Slerp(_baseLocalRotation, transform.localRotation, amplitude);
    }

    private bool ShouldBob()
    {
        if (days != null && days.WakingUp)
            return false;
        if (fps == null)
            return false;
        if (!fps.isMoving || !fps.AbleToMove || !fps.isAllowedToMove)
            return false;
        if (fps.characterController != null && !fps.characterController.isGrounded)
            return false;
        if (fps.PS != null && (fps.PS.Killed || fps.PS.IsJumpscared))
            return false;
        return true;
    }

    private AnimationClip GetDayClip()
    {
        int day = days != null ? Mathf.Clamp(Mathf.RoundToInt(days.CurrentDay), 1, 5) : 1;
        if (day <= 2)
            return day1and2Clip;
        if (day <= 4)
            return day3and4Clip;
        return day5Clip;
    }

    private void StopBob()
    {
        if (_activeClip == null)
            return;

        _activeClip = null;
        _clipTime = 0f;
        transform.localPosition = _baseLocalPosition;
        transform.localRotation = _baseLocalRotation;
    }
}
