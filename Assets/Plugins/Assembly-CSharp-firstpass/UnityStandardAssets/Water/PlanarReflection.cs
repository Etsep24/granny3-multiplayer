using UnityEngine;

namespace UnityStandardAssets.Water
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(WaterBase))]
    public class PlanarReflection : MonoBehaviour
    {
        public LayerMask reflectionMask;
        public bool reflectSkybox;
        public Color clearColor = Color.grey;
        public string reflectionSampler = "_ReflectionTex";
        public float clipPlaneOffset = 0.07f;

        public void WaterTileBeingRendered(Transform tr, Camera currentCam)
        {
        }
    }
}
