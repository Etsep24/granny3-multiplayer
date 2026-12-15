using UnityEngine;

public class SpecificAnimInitiate : MonoBehaviour
{
    public Animation Anim;

    private void Start()
    {
        if (Anim == null) Anim = GetComponent<Animation>();
    }

    public void PlayAnimation(string name)
    {
        if (Anim != null && !string.IsNullOrEmpty(name) && Anim.GetClip(name) != null)
            Anim.Play(name);
    }
}
