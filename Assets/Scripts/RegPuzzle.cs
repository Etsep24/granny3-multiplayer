using System.Collections;
using UnityEngine;

public class RegPuzzle : MonoBehaviour
{
    [Header("Core")]
    public GameObject requiredItem;
    public bool moreThanOne;
    public string failedText;
    public bool isTimed;
    public float timerEventTimed = 2f;
    public bool performedAction;

    [Header("Actions")]
    public UnityEngine.Events.UnityEvent performedEvent;
    public UnityEngine.Events.UnityEvent timedEvent;
    public UnityEngine.Events.UnityEvent performedEventNo;

    private void Start()
    {
    }

    private void Update()
    {
    }

    public void Interacted()
    {
        if (!moreThanOne && performedAction) return;

        bool hasRequired = true;
        if (requiredItem != null)
            hasRequired = requiredItem.activeInHierarchy;

        if (hasRequired)
        {
            performedAction = true;
            performedEvent?.Invoke();
            if (isTimed)
                StartCoroutine(InitiateTimedEvent());
        }
        else
        {
            performedEventNo?.Invoke();
            if ((performedEventNo == null || performedEventNo.GetPersistentEventCount() == 0) &&
                !string.IsNullOrEmpty(failedText))
            {
                var pr = Object.FindFirstObjectByType<PickRay>();
                pr?.TimedTextInitiate(failedText);
            }
        }
    }

    public IEnumerator InitiateTimedEvent()
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, timerEventTimed));
        timedEvent?.Invoke();
    }
}
