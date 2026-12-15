using System.Collections;
using UnityEngine;

public class GrenadeBoom : MonoBehaviour
{
    public GameObject Explosion;
    public float Timer = 2.5f;

    private void Start()
    {
        StartCoroutine(TimerExplosion());
    }

    private IEnumerator TimerExplosion()
    {
        yield return new WaitForSeconds(Mathf.Max(0.2f, Timer));
        if (Explosion != null)
            Instantiate(Explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
