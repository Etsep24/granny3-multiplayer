using UnityEngine;

public class DeathRagdoll : MonoBehaviour
{
    public GameObject Electrify;
    public bool ElectricDeath;
    public Animation Anim;

    private void Start()
    {
        if (Electrify != null) Electrify.SetActive(ElectricDeath);
        if (Anim != null && Anim.clip != null) Anim.Play();
    }
}
