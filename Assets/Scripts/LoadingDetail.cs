using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class LoadingDetail : MonoBehaviour
{
    public float SecondPass = 0.4f;

    private void Start()
    {
        StartCoroutine(TimerGo());
    }

    private IEnumerator TimerGo()
    {
        string[] frames = { "Loading", "Loading.", "Loading..", "Loading..." };
        int idx = 0;
        while (true)
        {
            MenuUIController.Instance?.SetLoadingText(frames[idx % frames.Length]);
            idx++;
            yield return new WaitForSeconds(SecondPass > 0f ? SecondPass : 0.4f);
        }
    }
}
