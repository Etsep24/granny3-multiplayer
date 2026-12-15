using UnityEngine;

public class TextManager : MonoBehaviour
{
    public float TimeF;
    public float Max = 3f;
    public float ActualTextAmount;

    private void Start()
    {
    }

    private void Update()
    {
        if (ActualTextAmount > 0f)
        {
            TimeF += Time.deltaTime;
            if (TimeF >= Max)
                Stop();
        }
    }

    public void Add()
    {
        ActualTextAmount += 1f;
        TimeF = 0f;
    }

    public void Stop()
    {
        ActualTextAmount = 0f;
        TimeF = 0f;
    }
}
