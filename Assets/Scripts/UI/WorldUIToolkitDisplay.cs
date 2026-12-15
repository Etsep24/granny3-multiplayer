using UnityEngine;
using UnityEngine.UIElements;

namespace Granny3OSP.UI
{
    /// <summary>
    /// Renders a UI Toolkit VisualTreeAsset onto a 3D quad via RenderTexture (replacing legacy World Space uGUI Canvases).
    /// </summary>
    public class WorldUIToolkitDisplay : MonoBehaviour
    {
        public string layoutResourcePath;
        public string labelElementName = "TextLocation";
        public Vector2Int resolution = new Vector2Int(512, 256);

        private UIDocument _doc;
        private PanelSettings _panelSettings;
        private RenderTexture _rt;
        private Label _label;
        private Material _quadMat;

        private void Awake()
        {
            InitializeDisplay();
        }

        public void InitializeDisplay()
        {
            if (_rt != null) return;

            _rt = new RenderTexture(resolution.x, resolution.y, 0, RenderTextureFormat.ARGB32);
            _rt.Create();

            _panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            _panelSettings.targetTexture = _rt;
            _panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            _panelSettings.referenceResolution = resolution;
            _panelSettings.clearColor = true;
            _panelSettings.colorClearValue = new Color(0f, 0f, 0f, 0f);
            var basePs = Resources.Load<PanelSettings>("UI/OSPPanelSettings");
            if (basePs != null && basePs.textSettings != null)
                _panelSettings.textSettings = basePs.textSettings;

            _doc = gameObject.GetComponent<UIDocument>();
            if (_doc == null) _doc = gameObject.AddComponent<UIDocument>();
            _doc.panelSettings = _panelSettings;

            if (!string.IsNullOrEmpty(layoutResourcePath))
            {
                var vta = Resources.Load<VisualTreeAsset>(layoutResourcePath);
                if (vta != null) _doc.visualTreeAsset = vta;
            }

            // Create quad renderer if none exists
            var mr = GetComponentInChildren<MeshRenderer>();
            if (mr == null)
            {
                var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(quad.GetComponent<Collider>());
                quad.transform.SetParent(transform, false);
                quad.transform.localScale = new Vector3(1f, (float)resolution.y / resolution.x, 1f);
                mr = quad.GetComponent<MeshRenderer>();
            }

            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlitShader != null)
            {
                _quadMat = new Material(unlitShader);
                _quadMat.SetFloat("_Surface", 1f);
                _quadMat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                _quadMat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                _quadMat.SetFloat("_ZWrite", 0f);
                _quadMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                _quadMat.renderQueue = 3000;
                _quadMat.mainTexture = _rt;
                mr.sharedMaterial = _quadMat;
            }

            RefreshLabelRef();
        }

        private void RefreshLabelRef()
        {
            if (_doc != null && _doc.rootVisualElement != null && !string.IsNullOrEmpty(labelElementName))
                _label = _doc.rootVisualElement.Q<Label>(labelElementName);
        }

        public void SetText(string text)
        {
            InitializeDisplay();
            if (_label == null) RefreshLabelRef();
            if (_label != null) _label.text = text;
        }

        private void OnDestroy()
        {
            if (_rt != null) { _rt.Release(); Destroy(_rt); }
            if (_panelSettings != null) Destroy(_panelSettings);
            if (_quadMat != null) Destroy(_quadMat);
        }
    }
}
