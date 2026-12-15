using UnityEngine;

public class BallColored : MonoBehaviour
{
    public Color[] RandomColor;

    private void Start()
    {
        if (RandomColor != null && RandomColor.Length > 0)
        {
            var r = GetComponent<Renderer>();
            if (r != null)
                r.material.color = RandomColor[Random.Range(0, RandomColor.Length)];
        }
    }
}
