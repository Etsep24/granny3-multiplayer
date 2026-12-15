using System.Collections.Generic;
using UnityEngine;

public class SeedManager : MonoBehaviour
{
    private class OriginalState
    {
        public Vector3 pos;
        public Quaternion rot;
        public bool active;
        public bool kinematic;
    }

    [Header("Items & Puzzles")]
    public List<GameObject> allItems = new List<GameObject>();
    public List<PuzzleDef> puzzleDefs = new List<PuzzleDef>();
    public List<string> requiredEscapeItemNames = new List<string>();

    [Header("Free Spawn Areas")]
    public SpawnArea[] spawnAreas;

    [Header("Seed Options")]
    public int Seed;
    public bool RandomizeSeed;

    [Header("Item Options")]
    public bool activatePlacedItems = true;
    public bool fillAllFreeSpawns = true;
    public bool Rigid;
    public float EscapeItemPuzzleChance = 0.65f;

    public System.Random rnd;
    public Dictionary<string, GameObject> itemsByName = new Dictionary<string, GameObject>();
    public HashSet<string> usedItemNames = new HashSet<string>();
    public HashSet<Transform> usedPuzzleSpawns = new HashSet<Transform>();
    public Dictionary<string, bool> puzzleHasItem = new Dictionary<string, bool>();

    private const int MaxAttempts = 50;
    private Dictionary<GameObject, OriginalState> originalStates = new Dictionary<GameObject, OriginalState>();
    private readonly Dictionary<string, string> _itemToPuzzle = new Dictionary<string, string>();
    private readonly Dictionary<string, PuzzleDef> _puzzlesByName = new Dictionary<string, PuzzleDef>();

    private void Awake()
    {
        SaveOriginalStates();
        BuildLookup();
    }

    private void Start()
    {
        if (GameSettingsKeys.GetBool(GameSettingsKeys.UnlockSeedSystem, false) &&
            GameSettingsKeys.GetBool(GameSettingsKeys.SeedSystemEnabled, false))
        {
            RandomizeSeed = GameSettingsKeys.GetBool(GameSettingsKeys.RandomSeed, true);
            Seed = RandomizeSeed ? Random.Range(10000, 999999) : PlayerPrefs.GetInt(GameSettingsKeys.GameSeed, 12345);
            PlayerPrefs.SetInt(GameSettingsKeys.GameSeed, Seed);
            PlayerPrefs.Save();
            GeneratePlacement();
            Granny3OSP.UI.GameHUDController.Instance?.RefreshGameInfoStats();
        }
    }

    public void GeneratePlacement()
    {
        BuildLookup();

        for (int attempt = 0; attempt < MaxAttempts; attempt++)
        {
            RestoreOriginalStates();
            rnd = new System.Random(Seed + attempt * 7919);
            usedItemNames.Clear();
            usedPuzzleSpawns.Clear();
            puzzleHasItem.Clear();
            _itemToPuzzle.Clear();

            if (spawnAreas != null)
            {
                foreach (var area in spawnAreas)
                {
                    if (area == null) continue;
                    area.currentItems = 0;
                    area.usedSpots = new List<Transform>();
                }
            }

            List<GameObject> shuffledItems = new List<GameObject>();
            foreach (var go in allItems)
            {
                if (go != null) shuffledItems.Add(go);
            }
            Shuffle(shuffledItems);

            // Place into puzzles first respecting priority, exclusions, forbidden combos & escape chance
            List<PuzzleDef> sortedPuzzles = new List<PuzzleDef>(puzzleDefs);
            sortedPuzzles.Sort((a, b) => (b != null ? b.Priority : 0).CompareTo(a != null ? a.Priority : 0));

            foreach (var puzzle in sortedPuzzles)
            {
                if (puzzle == null || puzzle.spawnPoint == null) continue;
                if (usedPuzzleSpawns.Contains(puzzle.spawnPoint)) continue;

                foreach (var itemGo in shuffledItems)
                {
                    string iName = GetItemName(itemGo);
                    if (usedItemNames.Contains(iName)) continue;
                    if (!IsItemAllowedForPuzzle(itemGo, puzzle)) continue;
                    if (!IsSafeContainerPlacement(itemGo, puzzle)) continue;

                    if (requiredEscapeItemNames != null && requiredEscapeItemNames.Contains(iName))
                    {
                        if (rnd.NextDouble() > Mathf.Clamp01(EscapeItemPuzzleChance))
                            continue;
                    }

                    PlaceItemAtTransform(itemGo, puzzle.spawnPoint, false);
                    usedItemNames.Add(iName);
                    usedPuzzleSpawns.Add(puzzle.spawnPoint);
                    puzzleHasItem[puzzle.puzzleName] = true;
                    _itemToPuzzle[iName] = puzzle.puzzleName;
                    var data = itemGo.GetComponent<ItemSeedData>();
                    if (data != null) data.assignedToSpot = true;
                    break;
                }
            }

            // Place remaining items into free spawn areas
            foreach (var itemGo in shuffledItems)
            {
                string iName = GetItemName(itemGo);
                if (usedItemNames.Contains(iName)) continue;

                PlaceItemInFreeArea(itemGo);
                usedItemNames.Add(iName);
                var data = itemGo.GetComponent<ItemSeedData>();
                if (data != null) data.assignedToSpot = true;
            }

            if (!DetectCircularDependencies())
                break;
        }
    }

    private string GetItemName(GameObject item)
    {
        if (item == null) return "";
        var data = item.GetComponent<ItemSeedData>();
        return data != null && !string.IsNullOrEmpty(data.itemName) ? data.itemName : item.name;
    }

    private void SaveOriginalStates()
    {
        originalStates.Clear();
        foreach (var go in allItems)
        {
            if (go == null) continue;
            var rb = go.GetComponent<Rigidbody>();
            originalStates[go] = new OriginalState
            {
                pos = go.transform.position,
                rot = go.transform.rotation,
                active = go.activeSelf,
                kinematic = rb != null && rb.isKinematic
            };
        }
    }

    public void RestoreOriginalStates()
    {
        foreach (var kvp in originalStates)
        {
            if (kvp.Key == null) continue;
            kvp.Key.transform.position = kvp.Value.pos;
            kvp.Key.transform.rotation = kvp.Value.rot;
            kvp.Key.SetActive(kvp.Value.active);
            var rb = kvp.Key.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = kvp.Value.kinematic;
                if (!rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
            var data = kvp.Key.GetComponent<ItemSeedData>();
            if (data != null) data.assignedToSpot = false;
        }
    }

    public PuzzleDef GetEffectivePuzzleOfItem(string itemName, HashSet<string> visited = null)
    {
        visited ??= new HashSet<string>();
        if (string.IsNullOrEmpty(itemName) || !visited.Add(itemName)) return null;
        if (_itemToPuzzle.TryGetValue(itemName, out string puzzleName) &&
            _puzzlesByName.TryGetValue(puzzleName, out var placedPuzzle))
            return placedPuzzle;

        foreach (var p in puzzleDefs)
        {
            if (p != null && p.requiredItemNames != null && p.requiredItemNames.Contains(itemName))
                return p;
        }
        return null;
    }

    public bool DetectCircularDependencies()
    {
        // Build item -> puzzle -> requiredItems graph and detect any cycle via 3-color DFS
        var state = new Dictionary<string, int>(); // 0=unvisited, 1=visiting, 2=visited

        bool HasCycle(string itemName)
        {
            if (string.IsNullOrEmpty(itemName)) return false;
            if (state.TryGetValue(itemName, out int st))
            {
                if (st == 1) return true;
                if (st == 2) return false;
            }
            state[itemName] = 1;

            if (_itemToPuzzle.TryGetValue(itemName, out string pName) &&
                _puzzlesByName.TryGetValue(pName, out var puz) &&
                puz != null && puz.requiredItemNames != null)
            {
                foreach (var req in puz.requiredItemNames)
                {
                    if (HasCycle(req))
                        return true;
                }
            }

            state[itemName] = 2;
            return false;
        }

        foreach (var itemName in _itemToPuzzle.Keys)
        {
            if (HasCycle(itemName))
                return true;
        }
        return false;
    }

    public bool IsItemAllowedForPuzzle(GameObject item, PuzzleDef puzzle)
    {
        if (item == null || puzzle == null) return false;
        string iName = GetItemName(item);

        if (puzzle.excludeItemNames != null && puzzle.excludeItemNames.Contains(iName))
            return false;
        if (puzzle.allowedItemNames != null && puzzle.allowedItemNames.Count > 0 && !puzzle.allowedItemNames.Contains(iName))
            return false;
        if (puzzle.requiredItemNames != null && puzzle.requiredItemNames.Contains(iName))
            return false;
        if (puzzle.forbiddenCombos != null)
        {
            foreach (var fc in puzzle.forbiddenCombos)
            {
                if (fc == null || fc.itemName != iName) continue;
                if (fc.forbiddenPuzzles != null && fc.forbiddenPuzzles.Contains(puzzle.puzzleName))
                    return false;
                if (!string.IsNullOrEmpty(fc.forbiddenItem) && puzzle.requiredItemNames != null &&
                    puzzle.requiredItemNames.Contains(fc.forbiddenItem))
                    return false;
            }
        }

        return true;
    }

    private bool IsSafeContainerPlacement(GameObject containerItem, PuzzleDef candidatePuzzle)
    {
        if (candidatePuzzle.requiredItemNames == null) return true;
        string iName = GetItemName(containerItem);
        return !candidatePuzzle.requiredItemNames.Contains(iName);
    }

    public void PlaceItemInFreeArea(GameObject item)
    {
        if (spawnAreas == null || spawnAreas.Length == 0 || item == null) return;
        List<SpawnArea> valid = new List<SpawnArea>();
        foreach (var area in spawnAreas)
        {
            if (area == null || area.freeSpots == null || area.freeSpots.Length == 0) continue;
            if (area.usedSpots == null) area.usedSpots = new List<Transform>();
            if (area.currentItems < area.maxItems || area.maxItems <= 0)
                valid.Add(area);
        }
        if (valid.Count == 0 && fillAllFreeSpawns)
        {
            foreach (var area in spawnAreas)
            {
                if (area != null && area.freeSpots != null && area.freeSpots.Length > 0)
                    valid.Add(area);
            }
        }
        if (valid.Count == 0) return;
        PlaceItemInSpecificFreeArea(item, valid[rnd.Next(valid.Count)]);
    }

    public void PlaceItemInSpecificFreeArea(GameObject item, SpawnArea area)
    {
        if (area == null || area.freeSpots == null || area.freeSpots.Length == 0) return;
        if (area.usedSpots == null) area.usedSpots = new List<Transform>();

        List<Transform> free = new List<Transform>();
        foreach (var t in area.freeSpots)
        {
            if (t != null && !area.usedSpots.Contains(t))
                free.Add(t);
        }
        if (free.Count == 0) free.AddRange(area.freeSpots);

        Transform chosen = free[rnd.Next(free.Count)];
        if (chosen != null)
        {
            PlaceItemAtTransform(item, chosen, true);
            area.usedSpots.Add(chosen);
            area.currentItems++;
        }
    }

    public void PlaceItemAtTransform(GameObject item, Transform t, bool isFreeSpawn)
    {
        if (item == null || t == null) return;
        item.transform.position = t.position;
        item.transform.rotation = t.rotation;
        if (activatePlacedItems) item.SetActive(true);
        if (item.TryGetComponent<Rigidbody>(out var rb))
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            if (Rigid) rb.isKinematic = true;
        }
    }

    public bool ValidatePuzzleDependencies() => !DetectCircularDependencies();

    public void BuildLookup()
    {
        itemsByName.Clear();
        _puzzlesByName.Clear();
        foreach (var go in allItems)
        {
            if (go == null) continue;
            string iName = GetItemName(go);
            if (!itemsByName.ContainsKey(iName))
                itemsByName[iName] = go;
        }
        foreach (var p in puzzleDefs)
        {
            if (p != null && !string.IsNullOrEmpty(p.puzzleName) && !_puzzlesByName.ContainsKey(p.puzzleName))
                _puzzlesByName[p.puzzleName] = p;
        }
    }

    public void Shuffle<T>(List<T> list)
    {
        if (rnd == null) rnd = new System.Random();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
