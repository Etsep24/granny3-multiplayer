using UnityEngine;

public class EnemyFootstep : MonoBehaviour
{
    public AudioSource FeetSource;
    public AudioClip[] House;
    public AudioClip[] Grass;
    public AudioClip[] Water;
    public float CurrentGround;
    public float RayDistance = 2f;
    public bool InWater;
    public Transform SPRayGround;
    public LayerMask LS;

    private void Update()
    {
        Transform origin = SPRayGround != null ? SPRayGround : transform;
        int mask = LS.value != 0 ? LS.value : ~0;
        if (Physics.Raycast(origin.position, Vector3.down, out RaycastHit hit, RayDistance, mask))
        {
            InWater = hit.collider.CompareTag("water");
            CurrentGround = hit.collider.CompareTag("grus") ? 1f : (InWater ? 2f : 0f);
        }
    }

    public void SoundEffectStep()
    {
        if (FeetSource == null) return;
        AudioClip[] pool = InWater ? Water : (CurrentGround > 0.5f ? Grass : House);
        if (pool == null || pool.Length == 0) return;
        AudioClip c = pool[Random.Range(0, pool.Length)];
        if (c != null) FeetSource.PlayOneShot(c);
    }
}
