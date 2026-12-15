using System.Collections;
using UnityEngine;

public class DoorLogic : MonoBehaviour
{
    public float OpeningTimer = 0.6f;
    public float ClosingTimer = 0.6f;
    public AudioSource Audio;
    public AudioClip CloseSound;
    public AudioClip OpenSound;
    public AudioClip LockedSound;
    public Animation AnimatedObject;
    public AnimationClip OpenAnimation;
    public AnimationClip CloseAnimation;
    public AnimationClip LockedAnim;
    public bool Locked;
    public bool LockpickAvailable;
    public bool lockPickHighSpedUp;
    public bool Closed = true;
    public bool CanBeLayer = true;
    public bool goThruDoor;
    public bool EnabledAnim;
    public float lockPickSpeed = 0.35f;
    public GameObject lockPickCollider;

    private bool _busy;
    private Coroutine _enemyPassRoutine;

    public bool EnemyPassingThrough { get; private set; }

    private void Start()
    {
        if (lockPickCollider != null)
            lockPickCollider.SetActive(Locked && LockpickAvailable);
    }

    private void Update()
    {
    }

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
        _enemyPassRoutine = null;
        EnemyPassingThrough = false;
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

    public void EnemyOpeningFromLockState()
    {
        if (EnemyPassingThrough) return;
        if (_enemyPassRoutine != null) StopCoroutine(_enemyPassRoutine);
        _enemyPassRoutine = StartCoroutine(EnemyOpeningFromLockStateTimed());
    }

    public IEnumerator EnemyOpeningFromLockStateTimed()
    {
        EnemyPassingThrough = true;
        Closed = false;
        if (Audio != null && OpenSound != null) Audio.PlayOneShot(OpenSound);
        if (AnimatedObject != null && OpenAnimation != null) AnimatedObject.Play(OpenAnimation.name);

        yield return new WaitForSeconds(Mathf.Max(2.2f, OpeningTimer + 1.8f));

        if (Locked)
        {
            Closed = true;
            if (Audio != null && CloseSound != null) Audio.PlayOneShot(CloseSound);
            if (AnimatedObject != null && CloseAnimation != null) AnimatedObject.Play(CloseAnimation.name);
            yield return new WaitForSeconds(Mathf.Max(0.15f, ClosingTimer));
        }

        EnemyPassingThrough = false;
        _enemyPassRoutine = null;
    }

    public void UnlockDoor(bool lockpick)
    {
        if (_enemyPassRoutine != null)
        {
            StopCoroutine(_enemyPassRoutine);
            _enemyPassRoutine = null;
        }
        EnemyPassingThrough = false;
        Locked = false;
        if (lockPickCollider != null) lockPickCollider.SetActive(false);
        if (lockpick)
            OpenAction();
    }
}
