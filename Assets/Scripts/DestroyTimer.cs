using System.Collections;
using UnityEngine;

public class DestroyTimer : MonoBehaviour
{
    public float TimeW = 3f;
    public bool onlyItself;

    private void Start()
    {
        StartCoroutine(TimerGoes());
    }

    private IEnumerator TimerGoes()
    {
        yield return new WaitForSeconds(Mathf.Max(0.05f, TimeW));
        if (onlyItself) gameObject.SetActive(false);
        else Destroy(gameObject);
    }
}
