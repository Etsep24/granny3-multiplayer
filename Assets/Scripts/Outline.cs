using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class Outline : MonoBehaviour
{
    public enum Mode
    {
        OutlineAll = 0,
        OutlineVisible = 1,
        OutlineHidden = 2,
        OutlineAndSilhouette = 3,
        SilhouetteOnly = 4
    }

    [Serializable]
    private class ListVector3
    {
        public List<Vector3> data;
    }

    private static readonly HashSet<Mesh> registeredMeshes = new HashSet<Mesh>();

    [SerializeField] private Mode outlineMode;
    [SerializeField] private Color outlineColor = Color.white;
    [Range(0f, 10f)]
    [SerializeField] private float outlineWidth = 2f;

    [Header("Optional")]
    [SerializeField]
    [Tooltip("Precompute enabled: Per-vertex calculations are performed in the editor and serialized with the object.")]
    private bool precomputeOutline = false;

    [SerializeField] [HideInInspector] private List<Mesh> bakeKeys = new List<Mesh>();
    [SerializeField] [HideInInspector] private List<ListVector3> bakeValues = new List<ListVector3>();

    private Renderer[] renderers;
    private Material outlineMaskMaterial;
    private Material outlineFillMaterial;
    private bool needsUpdate;

    public Mode OutlineMode
    {
        get => outlineMode;
        set { outlineMode = value; needsUpdate = true; }
    }

    public Color OutlineColor
    {
        get => outlineColor;
        set { outlineColor = value; needsUpdate = true; }
    }

    public float OutlineWidth
    {
        get => outlineWidth;
        set { outlineWidth = value; needsUpdate = true; }
    }

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();

        Shader maskShader = Shader.Find("Custom/Outline Mask");
        Shader fillShader = Shader.Find("Custom/Outline Fill");
        if (maskShader != null) outlineMaskMaterial = new Material(maskShader) { name = "OutlineMask (Instance)" };
        if (fillShader != null) outlineFillMaterial = new Material(fillShader) { name = "OutlineFill (Instance)" };

        LoadSmoothNormals();
        needsUpdate = true;
    }

    private void OnEnable()
    {
        if (PlayerPrefs.GetInt(GameSettingsKeys.Outlines, 5) <= 0)
            return;

        if (renderers == null || outlineMaskMaterial == null || outlineFillMaterial == null) return;
        foreach (var r in renderers)
        {
            if (r == null) continue;
            var mats = new List<Material>(r.sharedMaterials);
            if (!mats.Contains(outlineMaskMaterial)) mats.Add(outlineMaskMaterial);
            if (!mats.Contains(outlineFillMaterial)) mats.Add(outlineFillMaterial);
            r.materials = mats.ToArray();
        }
    }

    private void OnValidate()
    {
        needsUpdate = true;
        if ((!precomputeOutline && bakeKeys.Count != 0) || bakeKeys.Count != bakeValues.Count)
        {
            bakeKeys.Clear();
            bakeValues.Clear();
        }
        if (precomputeOutline && bakeKeys.Count == 0)
            Bake();
    }

    private void Update()
    {
        if (needsUpdate)
        {
            needsUpdate = false;
            UpdateMaterialProperties();
        }
    }

    private void OnDisable()
    {
        if (renderers == null) return;
        foreach (var r in renderers)
        {
            if (r == null) continue;
            var mats = new List<Material>(r.sharedMaterials);
            mats.Remove(outlineMaskMaterial);
            mats.Remove(outlineFillMaterial);
            r.materials = mats.ToArray();
        }
    }

    private void OnDestroy()
    {
        if (outlineMaskMaterial != null) Destroy(outlineMaskMaterial);
        if (outlineFillMaterial != null) Destroy(outlineFillMaterial);
    }

    private void Bake()
    {
        var bakedMeshes = new HashSet<Mesh>();
        foreach (var mf in GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null || !bakedMeshes.Add(mf.sharedMesh)) continue;
            var smoothNormals = SmoothNormals(mf.sharedMesh);
            bakeKeys.Add(mf.sharedMesh);
            bakeValues.Add(new ListVector3 { data = smoothNormals });
        }
    }

    private void LoadSmoothNormals()
    {
        foreach (var mf in GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null || !registeredMeshes.Add(mf.sharedMesh)) continue;
            int idx = bakeKeys.IndexOf(mf.sharedMesh);
            var smoothNormals = idx >= 0 ? bakeValues[idx].data : SmoothNormals(mf.sharedMesh);
            mf.sharedMesh.SetUVs(3, smoothNormals);
            if (mf.sharedMesh.subMeshCount > 1)
                CombineSubmeshes(mf.sharedMesh, mf.GetComponent<Renderer>().sharedMaterials);
        }
    }

    private List<Vector3> SmoothNormals(Mesh mesh)
    {
        var vertices = mesh.vertices;
        var normals = mesh.normals;
        var result = new List<Vector3>(normals);
        var map = new Dictionary<Vector3, Vector3>();

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 v = vertices[i];
            if (map.TryGetValue(v, out Vector3 acc))
                map[v] = acc + normals[i];
            else
                map[v] = normals[i];
        }
        for (int i = 0; i < vertices.Length; i++)
        {
            result[i] = map[vertices[i]].normalized;
        }
        return result;
    }

    private void CombineSubmeshes(Mesh mesh, Material[] materials)
    {
        if (mesh.subMeshCount == 1 || mesh.subMeshCount > materials.Length) return;
        mesh.subMeshCount++;
        mesh.SetTriangles(mesh.triangles, mesh.subMeshCount - 1);
    }

    private void UpdateMaterialProperties()
    {
        if (outlineMaskMaterial == null || outlineFillMaterial == null) return;
        outlineFillMaterial.SetColor("_OutlineColor", outlineColor);

        switch (outlineMode)
        {
            case Mode.OutlineAll:
                outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
                break;
            case Mode.OutlineVisible:
                outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
                outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
                break;
            case Mode.OutlineHidden:
                outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Greater);
                outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
                break;
            case Mode.OutlineAndSilhouette:
                outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
                outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
                break;
            case Mode.SilhouetteOnly:
                outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
                outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Greater);
                outlineFillMaterial.SetFloat("_OutlineWidth", 0f);
                break;
        }
    }
}
