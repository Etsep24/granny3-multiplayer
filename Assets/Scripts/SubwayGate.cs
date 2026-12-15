using UnityEngine;

public class SubwayGate : MonoBehaviour
{
    public bool smashedTheGateOut;
    public GameObject crashEffects;

    private void OnTriggerEnter(Collider other)
    {
        if (smashedTheGateOut) return;
        if (other.CompareTag("Player") || other.name.Contains("Train"))
        {
            smashedTheGateOut = true;
            if (crashEffects != null) crashEffects.SetActive(true);
            var anim = GetComponent<Animation>();
            if (anim != null && anim.clip != null) anim.Play();
        }
    }
}
