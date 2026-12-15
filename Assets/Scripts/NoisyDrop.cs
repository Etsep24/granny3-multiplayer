using UnityEngine;

public class NoisyDrop : MonoBehaviour
{
    public GameObject[] OtherNoises;
    public string AppliedTagName = "floor";

    private float _cooldown;

    private void Start()
    {
        _cooldown = 0.5f;
    }

    private void Update()
    {
        if (_cooldown > 0f) _cooldown -= Time.deltaTime;
    }

    private void OnTriggerStay(Collider other)
    {
        if (_cooldown > 0f) return;
        if (!string.IsNullOrEmpty(AppliedTagName) && !other.CompareTag(AppliedTagName)) return;

        _cooldown = 1.5f;
        if (OtherNoises != null)
        {
            foreach (var n in OtherNoises)
            {
                if (n != null) Instantiate(n, transform.position, Quaternion.identity);
            }
        }
    }
}
