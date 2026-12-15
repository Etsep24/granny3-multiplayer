using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Formats.Fbx.Exporter;
using UnityEditor.SceneManagement;
using UnityEngine;

public class AssetConversion : EditorWindow
{
    private static bool deleteOldAssets = true;

    [MenuItem("Tools/GrannyOSP/Convert & Purge .asset Meshes (FBX)")]
    public static void ShowWindow()
    {
        GetWindow<AssetConversion>("Mesh -> FBX Purger");
    }

    private void OnGUI()
    {
        GUILayout.Label("Safe .asset Mesh -> .fbx Converter", EditorStyles.boldLabel);
        GUILayout.Space(5);
        EditorGUILayout.HelpBox(
            "1. Select .asset Mesh files in the Project window.\n" +
            "2. Exports clean .fbx files (1:1 scale).\n" +
            "3. Re-links all Prefabs and .unity Scenes.\n" +
            "4. Skips rigged SkinnedMeshRenderers automatically.\n" +
            "5. Deletes .asset files ONLY if 0 references remain.",
            MessageType.Info);

        deleteOldAssets = EditorGUILayout.Toggle("Delete .asset files after verify", deleteOldAssets);
        GUILayout.Space(10);

        if (GUILayout.Button("Convert Selected .asset Meshes", GUILayout.Height(35)))
        {
            RunConversion();
        }
    }

    private static void RunConversion()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        UnityEngine.Object[] selected = Selection.GetFiltered(typeof(Mesh), SelectionMode.Assets);
        if (selected.Length == 0)
        {
            EditorUtility.DisplayDialog("No Meshes Selected", "Select one or more .asset Mesh files in the Project window first.", "OK");
            return;
        }

        HashSet<Mesh> riggedMeshes = FindAllRiggedMeshes();
        Dictionary<Mesh, Mesh> meshSwapMap = new Dictionary<Mesh, Mesh>();
        Dictionary<Mesh, string> assetPathsToPurge = new Dictionary<Mesh, string>();

        try
        {
            EditorUtility.DisplayProgressBar("Step 1/4: Exporting FBX", "Exporting static .asset meshes...", 0.1f);

            foreach (Mesh oldMesh in selected)
            {
                string oldPath = AssetDatabase.GetAssetPath(oldMesh);
                if (!oldPath.EndsWith(".asset")) continue;

                if (riggedMeshes.Contains(oldMesh))
                {
                    Debug.LogWarning($"[Skipped Rigged Mesh] '{oldMesh.name}' is used by a SkinnedMeshRenderer.");
                    continue;
                }

                string fbxPath = Path.ChangeExtension(oldPath, ".fbx");

                GameObject temp = new GameObject(oldMesh.name);
                temp.AddComponent<MeshFilter>().sharedMesh = oldMesh;
                ModelExporter.ExportObject(fbxPath, temp);
                DestroyImmediate(temp);

                AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);

                ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                if (importer != null)
                {
                    importer.useFileScale = false;
                    importer.globalScale = 1.0f;
                    importer.SaveAndReimport();
                }

                Mesh newFbxMesh = AssetDatabase.LoadAssetAtPath<Mesh>(fbxPath);
                if (newFbxMesh != null)
                {
                    meshSwapMap[oldMesh] = newFbxMesh;
                    assetPathsToPurge[oldMesh] = oldPath;
                }
            }

            if (meshSwapMap.Count == 0)
            {
                Debug.Log("No eligible static .asset meshes converted.");
                return;
            }

            EditorUtility.DisplayProgressBar("Step 2/4: Updating Prefabs", "Scanning and re-linking prefabs...", 0.4f);
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                bool dirty = ReplaceMeshesInHierarchy(prefab, meshSwapMap);
                if (dirty) PrefabUtility.SavePrefabAsset(prefab);
            }

            EditorUtility.DisplayProgressBar("Step 3/4: Updating Scenes", "Opening and re-linking scenes...", 0.7f);
            string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" });
            string originalScenePath = EditorSceneManager.GetActiveScene().path;

            foreach (string guid in sceneGuids)
            {
                string scenePath = AssetDatabase.GUIDToAssetPath(guid);
                var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                bool sceneDirty = false;

                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    if (ReplaceMeshesInHierarchy(root, meshSwapMap))
                        sceneDirty = true;
                }

                if (sceneDirty)
                {
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"[Updated Scene] {scenePath}");
                }
            }

            if (!string.IsNullOrEmpty(originalScenePath))
                EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);

            AssetDatabase.SaveAssets();

            EditorUtility.DisplayProgressBar("Step 4/4: Verifying & Purging", "Checking remaining dependencies...", 0.9f);
            int purgedCount = 0;

            if (deleteOldAssets)
            {
                HashSet<string> stillReferenced = GetAllReferencedAssetPaths();
                foreach (var kvp in assetPathsToPurge)
                {
                    if (!stillReferenced.Contains(kvp.Value))
                    {
                        AssetDatabase.DeleteAsset(kvp.Value);
                        purgedCount++;
                    }
                    else
                    {
                        Debug.LogWarning($"[Kept for Safety] '{kvp.Value}' still has references somewhere and was NOT deleted.");
                    }
                }
            }

            AssetDatabase.Refresh();
            Debug.Log($"[Complete] Converted {meshSwapMap.Count} meshes to FBX. Safely deleted {purgedCount} unreferenced .asset files.");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    private static bool ReplaceMeshesInHierarchy(GameObject root, Dictionary<Mesh, Mesh> swapMap)
    {
        bool modified = false;

        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh != null && swapMap.TryGetValue(mf.sharedMesh, out Mesh replacement))
            {
                mf.sharedMesh = replacement;
                modified = true;
            }
        }

        foreach (var mc in root.GetComponentsInChildren<MeshCollider>(true))
        {
            if (mc.sharedMesh != null && swapMap.TryGetValue(mc.sharedMesh, out Mesh replacement))
            {
                mc.sharedMesh = replacement;
                modified = true;
            }
        }

        return modified;
    }

    private static HashSet<Mesh> FindAllRiggedMeshes()
    {
        HashSet<Mesh> rigged = new HashSet<Mesh>();
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        foreach (string guid in prefabGuids)
        {
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (go == null) continue;
            foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.sharedMesh != null) rigged.Add(smr.sharedMesh);
            }
        }
        return rigged;
    }

    private static HashSet<string> GetAllReferencedAssetPaths()
    {
        HashSet<string> deps = new HashSet<string>();
        string[] allAssets = AssetDatabase.FindAssets("", new[] { "Assets" });
        foreach (string guid in allAssets)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.EndsWith(".asset")) continue;
            foreach (string dep in AssetDatabase.GetDependencies(path, false))
            {
                deps.Add(dep);
            }
        }
        return deps;
    }
}
