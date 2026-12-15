using UnityEngine;

namespace UnityStandardAssets.Water
{
    [RequireComponent(typeof(WaterBase))]
    [ExecuteInEditMode]
    public class SpecularLighting : MonoBehaviour
    {
        public Transform specularLight;
        private WaterBase m_WaterBase;

        public void Start()
        {
            m_WaterBase = GetComponent<WaterBase>();
        }

        public void Update()
        {
            if (m_WaterBase == null) m_WaterBase = GetComponent<WaterBase>();
            if (specularLight != null && m_WaterBase != null && m_WaterBase.sharedMaterial != null)
            {
                m_WaterBase.sharedMaterial.SetVector("_WorldLightDir", -specularLight.forward);
            }
        }
    }
}
