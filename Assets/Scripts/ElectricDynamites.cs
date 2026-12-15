using System;
using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class ElectricDynamites : MonoBehaviour
{
    [Serializable]
    public class Spawns
    {
        public Transform transform;
        public string locationName;
    }

    [Header("Main Logic")]
    public GameObject elecDynamites;
    public GameObject dynamiteBox;
    public float normalSpawnTimer = 60f;
    public float restrictedSpawnTimer = 30f;
    public int lastSpawnI = -1;

    [Header("Spawns")]
    public Spawns[] spawnsElectricDynamite;
    public GameObject currentTarget;

    [Header("Tracker")]
    public GameObject trackerHand;
    public WorldUIToolkitDisplay locationDisplay;

    private string _currentLocationName = "";

    private void Start()
    {
        bool nightOrExtras = GameSettingsKeys.GetBool(GameSettingsKeys.ExtrasEnabled, false) ||
                             GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false);
        if (!nightOrExtras && elecDynamites != null)
            return;

        StartCoroutine(DynamiteSpawn());
    }

    private void Update()
    {
        if (trackerHand != null && trackerHand.activeInHierarchy && locationDisplay != null)
            locationDisplay.SetText(_currentLocationName);
    }

    private IEnumerator DynamiteSpawn()
    {
        while (true)
        {
            float wait = DifficultyLevel.Current >= 2
                ? Mathf.Max(15f, restrictedSpawnTimer)
                : Mathf.Max(20f, normalSpawnTimer);

            yield return new WaitForSeconds(wait);

            if (spawnsElectricDynamite != null && spawnsElectricDynamite.Length > 0 && elecDynamites != null)
            {
                int idx = UnityEngine.Random.Range(0, spawnsElectricDynamite.Length);
                if (idx == lastSpawnI && spawnsElectricDynamite.Length > 1)
                    idx = (idx + 1) % spawnsElectricDynamite.Length;
                lastSpawnI = idx;

                var sp = spawnsElectricDynamite[idx];
                if (sp != null && sp.transform != null)
                {
                    currentTarget = Instantiate(elecDynamites, sp.transform.position, sp.transform.rotation);
                    _currentLocationName = sp.locationName;
                    locationDisplay?.SetText(_currentLocationName);
                }
            }
        }
    }
}
