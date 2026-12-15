using UnityEngine;

namespace UnityStandardAssets.Water
{
    [ExecuteInEditMode]
    public class Water : MonoBehaviour
    {
        public enum WaterMode
        {
            Simple = 0,
            Reflective = 1,
            Refractive = 2
        }

        public WaterMode waterMode = WaterMode.Simple;
        public bool disablePixelLights = true;
        public int textureSize = 256;
        public float clipPlaneOffset = 0.07f;
        public LayerMask reflectLayers = -1;
        public LayerMask refractLayers = -1;

        private void Update()
        {
            Renderer r = GetComponent<Renderer>();
            if (!r) return;
            Material mat = r.sharedMaterial;
            if (!mat) return;

            if (mat.HasProperty("WaveSpeed") && mat.HasProperty("_WaveScale") && mat.HasProperty("_WaveOffset"))
            {
                Vector4 waveSpeed = mat.GetVector("WaveSpeed");
                float waveScale = mat.GetFloat("_WaveScale");
                float t = Time.time / 20.0f;

                Vector4 offsetClamped = new Vector4(
                    Mathf.Repeat(waveSpeed.x * t * waveScale, 1f),
                    Mathf.Repeat(waveSpeed.y * t * waveScale, 1f),
                    Mathf.Repeat(waveSpeed.z * t * waveScale * 0.5f, 1f),
                    Mathf.Repeat(waveSpeed.w * t * waveScale * 0.5f, 1f));
                mat.SetVector("_WaveOffset", offsetClamped);
            }
            else if (Application.isPlaying && mat.HasProperty("_BaseMap"))
            {
                float t = Time.time * 0.04f;
                mat.SetTextureOffset("_BaseMap", new Vector2(Mathf.Repeat(t, 1f), Mathf.Repeat(t * 0.5f, 1f)));
            }
        }
    }
}
