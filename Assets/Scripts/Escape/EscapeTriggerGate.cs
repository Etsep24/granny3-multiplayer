using UnityEngine;

public class EscapeTriggerGate : MonoBehaviour
{
    public Escapes Escapes;
    public bool Stopped;
    public AI_Granny AI1;
    public AI_Grandpa AI2;
    public bool spotted;

    private void OnTriggerEnter(Collider other)
    {
        if (Stopped || !other.CompareTag("Player")) return;
        Stopped = true;
        // Achievement-only flag (EX_Kirky); does not block escaping.
        spotted = (AI1 != null && AI1.IsChasing) && (AI2 != null && AI2.IsChasing);
        Escapes?.EscapeGate();
    }
}
