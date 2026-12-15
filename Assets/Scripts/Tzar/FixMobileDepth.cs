using UnityEngine;
using UnityEngine.Rendering;

namespace Tzar
{
    [ExecuteInEditMode]
    public class FixMobileDepth : MonoBehaviour
    {
        private void Awake()
        {
            var cam = GetComponent<Camera>();
            if (cam != null)
                cam.depthTextureMode |= DepthTextureMode.Depth;
        }
    }
}
