using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Interactive : MonoBehaviour
{
    [Header("Core")]
    public bool isTimed;
    public float timerEventTimed = 2f;
    public bool isOneTimeAction;
    public bool performedAction;

    [Header("Actions")]
    public UnityEvent performedEvent;
    public UnityEvent timedEvent;

    private void Start()
    {
    }

    private void Update()
    {
    }

    public void Interacted()
    {
        if (isOneTimeAction && performedAction) return;
        performedAction = true;
        performedEvent?.Invoke();
        if (isTimed)
            StartCoroutine(InitiateTimedEvent());
    }

    public IEnumerator InitiateTimedEvent()
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, timerEventTimed));
        timedEvent?.Invoke();
    }
}
