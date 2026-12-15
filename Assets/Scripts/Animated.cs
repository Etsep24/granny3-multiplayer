using System.Collections;
using UnityEngine;

public class Animated : MonoBehaviour
{
    public float OpeningTimer = 0.6f;
    public float ClosingTimer = 0.6f;
    public AudioSource Audio;
    public AudioClip CloseSound;
    public AudioClip OpenSound;
    public AudioClip LockedSound;
    public bool Locked;
    public bool Closed = true;
    public Animation AnimatedObject;
    public AnimationClip OpenAnimation;
    public AnimationClip CloseAnimation;
    public AnimationClip LockedAnim;
    public bool CanBeLayer = true;
    public bool GoThru;
    public bool EnabledAnim;

    private bool _busy;

    public void OpenAction()
    {
        if (_busy || !Closed) return;
        if (Locked)
        {
            if (Audio != null && LockedSound != null) Audio.PlayOneShot(LockedSound);
            if (AnimatedObject != null && LockedAnim != null) AnimatedObject.Play(LockedAnim.name);
            return;
        }
        StartCoroutine(OpeningAction());
    }

    public void CloseAction()
    {
        if (_busy || Closed) return;
        StartCoroutine(ClosingAction());
    }

    public void OpeningClosingAttempts()
    {
        if (Locked)
        {
            if (Audio != null && LockedSound != null) Audio.PlayOneShot(LockedSound);
            if (AnimatedObject != null && LockedAnim != null) AnimatedObject.Play(LockedAnim.name);
            return;
        }
        if (Closed) OpenAction();
        else CloseAction();
    }

    public void AttemptCloseNewDay()
    {
        StopAllCoroutines();
        _busy = false;
        Closed = true;
        if (AnimatedObject != null && CloseAnimation != null)
            AnimatedObject.Play(CloseAnimation.name);
    }

    private IEnumerator OpeningAction()
    {
        _busy = true;
        Closed = false;
        if (Audio != null && OpenSound != null) Audio.PlayOneShot(OpenSound);
        if (AnimatedObject != null && OpenAnimation != null) AnimatedObject.Play(OpenAnimation.name);
        yield return new WaitForSeconds(Mathf.Max(0.15f, OpeningTimer));
        _busy = false;
    }

    private IEnumerator ClosingAction()
    {
        _busy = true;
        Closed = true;
        if (Audio != null && CloseSound != null) Audio.PlayOneShot(CloseSound);
        if (AnimatedObject != null && CloseAnimation != null) AnimatedObject.Play(CloseAnimation.name);
        yield return new WaitForSeconds(Mathf.Max(0.15f, ClosingTimer));
        _busy = false;
    }

    public void UnlockAnimated()
    {
        Locked = false;
        OpenAction();
    }

    private void Update()
    {
    }
}
