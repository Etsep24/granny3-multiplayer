using UnityEngine;

public class ImpactEffect : MonoBehaviour
{
    public GameObject playerHead;

    private void Start()
    {
        var se = Object.FindFirstObjectByType<ScreenEffects>();
        se?.HurtPlayer();
    }

    private void Update()
    {
    }
}
