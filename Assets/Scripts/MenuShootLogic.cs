using System.Collections;
using UnityEngine;

public class MenuShootLogic : MonoBehaviour
{
    public GameObject Smoke;
    public Transform Spawner;
    public AudioSource Shot;
    public MenuEntityRoutine MER;

    public void Shoot()
    {
        if (Shot != null) Shot.Play();
        if (Smoke != null && Spawner != null)
            Instantiate(Smoke, Spawner.position, Spawner.rotation);
        StartCoroutine(TimerGoSearch());
    }

    private IEnumerator TimerGoSearch()
    {
        yield return new WaitForSeconds(0.8f);
        MER?.WindInSearch();
    }
}
