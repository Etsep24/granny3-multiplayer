using UnityEngine;

/// <summary>
/// clamped procedural spine/neck/head look-at controller applied in LateUpdate after
/// legacy Animation evaluation, replacing the non-functional ootii stub DLL.
/// we cooking good
/// </summary>
public class HeadLookController : MonoBehaviour
{
    public Transform characterRoot;
    public Transform spineBone;
    public Transform neckBone;
    public Transform headBone;
    public Transform target;

    [Header("Tracking Limits")]
    public bool trackingEnabled;
    public float maxVisionAngle = 105f;
    public float maxYawAngle = 78f;
    public float maxPitchAngle = 55f;
    public float turnSpeed = 40f;

    [Header("Bone Weights (should sum to ~1)")]
    public float spineWeight = 0.15f;
    public float neckWeight = 0.25f;
    public float headWeight = 0.6f;

    private float _currentYaw;
    private float _currentPitch;

    public void Configure(Transform root)
    {
        characterRoot = root != null ? root : transform;
        if (headBone == null)
            headBone = FindChildByAnyName(transform, "Bip01 Head", "head", "Head");
        if (neckBone == null)
            neckBone = FindChildByAnyName(transform, "Bip01 Neck", "Neck", "neck");
        if (spineBone == null)
            spineBone = FindChildByAnyName(transform, "Bip01 Spine3", "Spine2", "Bip01 Spine2");
    }

    private void Awake()
    {
        if (characterRoot == null || headBone == null)
            Configure(characterRoot != null ? characterRoot : transform.root);
    }

    private void OnDisable()
    {
        _currentYaw = 0f;
        _currentPitch = 0f;
    }

    private void LateUpdate()
    {
        if (Paused.IsPaused) return;
        if (characterRoot == null) characterRoot = transform;
        if (headBone == null) return;

        float desiredYaw = 0f;
        float desiredPitch = 0f;

        if (trackingEnabled && target != null)
        {
            Vector3 toTarget = target.position - headBone.position;
            if (toTarget.sqrMagnitude > 0.001f)
            {
                Vector3 localDir = characterRoot.InverseTransformDirection(toTarget.normalized);
                float rawYaw = Mathf.Atan2(localDir.x, localDir.z) * Mathf.Rad2Deg;
                float horiz = Mathf.Sqrt(localDir.x * localDir.x + localDir.z * localDir.z);
                float rawPitch = -Mathf.Atan2(localDir.y, Mathf.Max(0.0001f, horiz)) * Mathf.Rad2Deg;

                if (Mathf.Abs(rawYaw) <= maxVisionAngle)
                {
                    desiredYaw = Mathf.Clamp(rawYaw, -maxYawAngle, maxYawAngle);
                    desiredPitch = Mathf.Clamp(rawPitch, -maxPitchAngle, maxPitchAngle);
                }
            }
        }

        float t = 1f - Mathf.Exp(-Mathf.Max(0.1f, turnSpeed) * Time.deltaTime);
        _currentYaw = Mathf.Lerp(_currentYaw, desiredYaw, t);
        _currentPitch = Mathf.Lerp(_currentPitch, desiredPitch, t);

        if (Mathf.Abs(_currentYaw) < 0.01f && Mathf.Abs(_currentPitch) < 0.01f)
            return;

        ApplyBoneOffset(spineBone, spineWeight);
        ApplyBoneOffset(neckBone, neckWeight);
        ApplyBoneOffset(headBone, headWeight);
    }

    private void ApplyBoneOffset(Transform bone, float weight)
    {
        if (bone == null || weight <= 0f) return;
        Quaternion delta = Quaternion.AngleAxis(_currentYaw * weight, characterRoot.up) *
                           Quaternion.AngleAxis(_currentPitch * weight, characterRoot.right);
        bone.rotation = delta * bone.rotation;
    }

    private static Transform FindChildByAnyName(Transform root, params string[] names)
    {
        if (root == null || names == null) return null;
        foreach (string n in names)
        {
            var found = FindChildExact(root, n);
            if (found != null) return found;
        }
        return null;
    }

    private static Transform FindChildExact(Transform parent, string targetName)
    {
        if (string.Equals(parent.name.Trim(), targetName, System.StringComparison.OrdinalIgnoreCase))
            return parent;
        for (int i = 0; i < parent.childCount; i++)
        {
            var found = FindChildExact(parent.GetChild(i), targetName);
            if (found != null) return found;
        }
        return null;
    }
}
