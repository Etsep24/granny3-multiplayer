using System.Collections;
using UnityEngine;

public class SpikeMelt : MonoBehaviour
{
    public float spikeMeltTimer = 6f;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(Mathf.Max(0.5f, spikeMeltTimer));
        var rend = GetComponent<Renderer>();
        float t = 0f;
        Color c = rend != null && rend.material != null ? rend.material.color : Color.white;
        while (t < 1.5f)
        {
            t += Time.deltaTime;
            if (rend != null && rend.material != null)
            {
                c.a = Mathf.Lerp(1f, 0f, t / 1.5f);
                rend.material.color = c;
            }
            yield return null;
        }
        Destroy(gameObject);
    }
}
