using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoneSpawnLogic : MonoBehaviour
{
    public GameObject stoneObj;
    public float spawnTimer = 25f;
    public float minX = -15f;
    public float maxX = 15f;
    public float minZ = -15f;
    public float maxZ = 15f;
    public List<GameObject> spawnedRocks = new List<GameObject>();

    private void Start()
    {
        SpawnStones();
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Mathf.Max(5f, spawnTimer));
            CleanupList();
            if (spawnedRocks.Count < 4)
                SpawnStones();
        }
    }

    public void CleanupList()
    {
        for (int i = spawnedRocks.Count - 1; i >= 0; i--)
        {
            if (spawnedRocks[i] == null || !spawnedRocks[i].activeInHierarchy)
                spawnedRocks.RemoveAt(i);
        }
    }

    public void WipeOutStones()
    {
        foreach (var r in spawnedRocks)
            if (r != null) Destroy(r);
        spawnedRocks.Clear();
    }

    public void SpawnStones()
    {
        if (stoneObj == null) return;
        for (int i = spawnedRocks.Count; i < 4; i++)
        {
            Vector3 pos = new Vector3(Random.Range(minX, maxX), transform.position.y + 1.5f, Random.Range(minZ, maxZ));
            if (Physics.Raycast(pos + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 12f))
                pos = hit.point + Vector3.up * 0.1f;
            GameObject stone = Instantiate(stoneObj, pos, Quaternion.identity);
            spawnedRocks.Add(stone);
        }
    }
}
