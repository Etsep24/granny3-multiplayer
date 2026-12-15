using UnityEngine;

public class DBC : MonoBehaviour
{
    public GameObject dynamite;
    public Animation boxAnim;
    public bool stopped;
    public GameObject disappearEffect;

    private void Update()
    {
        if (stopped) return;
        if (dynamite != null && !dynamite.activeInHierarchy)
        {
            stopped = true;
            if (disappearEffect != null) disappearEffect.SetActive(true);
            if (boxAnim != null) boxAnim.Play();
        }
    }
}
