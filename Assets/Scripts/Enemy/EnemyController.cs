using UnityEngine;
using UnityEngine.AI;
using Granny3OSP.UI;

public class EnemyController : MonoBehaviour
{
    public GameObject GrannyStuff;
    public GameObject GrandpaStuff;
    public GameObject Grandpa;
    public GameObject Granny;
    public GameObject Slendrina;
    public FallingHolder FallingHolder;
    public HE_Spawn SpawnCheck;
    public Transform Pos1Granny, Pos2Granny, Pos3Granny, Pos4Granny;
    public Transform Pos1Grandpa, Pos2Grandpa, Pos3Grandpa, Pos4Grandpa;
    public Transform SlendrinaStartPos;
    public bool GrannyKilled;
    public float TimerGrannyRecover;
    public float MaxTimerRecoverGranny = 60f;
    public bool GrandpaKilled;
    public float TimerGrandpaRecover;
    public float MaxTimerRecoverGrandpa = 60f;
    public Transform RagdollPSGranny;
    public GameObject RagdollGranny;
    public GameObject RagdollGrannyFrozen;
    public GameObject RagdollGrannyCrystal;
    public Transform RagdollPSGrandpa;
    public Transform RagdollPSGrandpaBed;
    public GameObject RagdollGrandpa;
    public GameObject RagdollGrandpaFrozen;
    public GameObject RagdollGrandpaCrystal;
    public GameObject GrandpaBed;
    public GameObject ShotgunGrandpaBed;
    public float TimerInBed;
    public float MaxBedSleep = 18f;
    public GameObject ShotgunGrandpa;
    public TeddyHunt TH;
    public GameObject N1;
    public GameObject N2;
    public EnemyFootstep EF1;
    public EnemyFootstep EF2;
    public Escapes ES;
    public Transform Bedroom1Spot;
    public Transform Bedroom2Spot;
    public Transform CouchSpot;
    public Transform ShotgunBedSpot_1;
    public Transform ShotgunBedSpot_2;
    public Transform ShotgunCouchSpot;

    private Days _days;
    private bool _grannySpawnChecked;
    private float _dayBeganTime = -1f;

    private void Start()
    {
        _days = FindFirstObjectByType<Days>();

        int diff = DifficultyLevel.Current;
        float recover = diff switch
        {
            0 => 150f,
            1 => 90f,
            2 => 60f,
            3 => 30f,
            _ => 15f
        };
        MaxTimerRecoverGranny = recover;
        MaxTimerRecoverGrandpa = recover;

        if (Granny != null) Granny.SetActive(false);
        if (Grandpa != null) Grandpa.SetActive(false);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;

        CheckGrannySpawnedAfterIntro();

        if (GrannyKilled)
        {
            TimerGrannyRecover -= Time.deltaTime;
            if (TimerGrannyRecover <= 0f)
            {
                GrannyKilled = false;
                GameHUDController.Instance?.SetGrannyGoneText("");
                SpawnGranny();
            }
        }

        if (GrandpaKilled)
        {
            TimerGrandpaRecover -= Time.deltaTime;
            if (TimerGrandpaRecover <= 0f)
            {
                GrandpaKilled = false;
                GameHUDController.Instance?.SetGrandpaGoneText("");
                SpawnGrandpa();
            }
        }

        if (GrandpaBed == null) return;
        if (!GrandpaBed.activeSelf)
        {
            TimerInBed = 0f;
        }
        else
        {
            TimerInBed += Time.deltaTime;
            if (TimerInBed >= MaxBedSleep && !GrandpaKilled)
            {
                GrandpaBed.SetActive(false);
                MurderNoise2();
                if (Grandpa != null)
                {
                    Grandpa.SetActive(true);
                    var ai = Grandpa.GetComponent<AI_Grandpa>();
                    if (ai != null)
                    {
                        ai.enabled = true;
                        ai.ResetAIDecision();
                    }
                }
            }
        }

        if (ShotgunGrandpaBed != null && ShotgunGrandpa != null)
            ShotgunGrandpaBed.SetActive(ShotgunGrandpa.activeSelf);
    }

    private void CheckGrannySpawnedAfterIntro()
    {
        if (_grannySpawnChecked) return;

        if (_days == null || !_days.BeganDay)
        {
            _dayBeganTime = -1f;
            return;
        }

        if (_dayBeganTime < 0f)
        {
            _dayBeganTime = Time.time;
            return;
        }

        if (Time.time - _dayBeganTime < 0.5f) return;

        _grannySpawnChecked = true;
        bool enabled = GameSettingsKeys.GetBool(GameSettingsKeys.GrannyEnabled, true);
        bool active = Granny != null && Granny.activeInHierarchy;
        if (enabled && !GrannyKilled && !active)
        {
#if UNITY_EDITOR
            Debug.LogWarning("[EnemyController] Granny was inactive after intro; forcing SpawnGranny().");
#endif
            SpawnGranny();
        }
    }

    // type: 0 = normal ragdoll, 1 = ice/frozen, 2 = crystal/lava
    public void GrannyDeathS(int type, bool isSling)
    {
        if (GrannyKilled) return;
        GrannyKilled = true;
        if (ES != null) ES.UsedWPOnce = true;

        if (Granny != null)
        {
            var ai = Granny.GetComponent<AI_Granny>();
            ai?.DeadDisable();
        }

        GameObject prefab = type == 1 ? RagdollGrannyFrozen : (type == 2 ? RagdollGrannyCrystal : RagdollGranny);
        if (prefab != null)
        {
            Transform sp = RagdollPSGranny != null ? RagdollPSGranny : (Granny != null ? Granny.transform : transform);
            Instantiate(prefab, sp.position, sp.rotation);
        }

        TimerGrannyRecover = MaxTimerRecoverGranny;
        ShowGoneMessage(true, MaxTimerRecoverGranny);
    }

    public void GrandpaDeathS(int type, bool isSling)
    {
        if (GrandpaKilled) return;
        GrandpaKilled = true;
        if (ES != null) ES.UsedWPOnce = true;

        if (Grandpa != null)
        {
            var ai = Grandpa.GetComponent<AI_Grandpa>();
            ai?.DeadDisable();
        }

        GameObject prefab = type == 1 ? RagdollGrandpaFrozen : (type == 2 ? RagdollGrandpaCrystal : RagdollGrandpa);
        if (prefab != null)
        {
            Transform sp = RagdollPSGrandpa != null ? RagdollPSGrandpa : (Grandpa != null ? Grandpa.transform : transform);
            Instantiate(prefab, sp.position, sp.rotation);
        }

        TimerGrandpaRecover = MaxTimerRecoverGrandpa;
        ShowGoneMessage(false, MaxTimerRecoverGrandpa);
    }

    public void GrandpaDeathSBed(int type, bool isSling)
    {
        if (GrandpaBed != null) GrandpaBed.SetActive(false);
        GrandpaDeathS(type, isSling);
    }

    private void ShowGoneMessage(bool isGranny, float seconds)
    {
        string who = isGranny ? "Granny" : "Grandpa";
        string timeLabel = seconds >= 140f ? "2 minutes and 30 seconds"
            : seconds >= 85f ? "1 minute and 30 seconds"
            : seconds >= 55f ? "1 minute "
            : seconds >= 25f ? "30 seconds "
            : "15 seconds ";
        string msg = $"{who} is now gone for {timeLabel}";
        if (isGranny) GameHUDController.Instance?.SetGrannyGoneText(msg);
        else GameHUDController.Instance?.SetGrandpaGoneText(msg);
    }

    public void MurderNoise1()
    {
        string tag = Granny != null && Granny.TryGetComponent<AI_Granny>(out var ai) && !string.IsNullOrEmpty(ai.NoiseObjectTag)
            ? ai.NoiseObjectTag
            : "noiseobject";
        foreach (var obj in GameObject.FindGameObjectsWithTag(tag))
            Destroy(obj);
    }

    public void MurderNoise2()
    {
        string tag = Grandpa != null && Grandpa.TryGetComponent<AI_Grandpa>(out var ai) && !string.IsNullOrEmpty(ai.NoiseObjectTag)
            ? ai.NoiseObjectTag
            : "noiseobject_grandpa";
        foreach (var obj in GameObject.FindGameObjectsWithTag(tag))
            Destroy(obj);
    }

    public void EnemyRearrange()
    {
        GrannyKilled = false;
        GrandpaKilled = false;
        _grannySpawnChecked = false;
        _dayBeganTime = -1f;
        if (Granny != null) Granny.SetActive(false);
        if (Grandpa != null) Grandpa.SetActive(false);
        SpawnCheck?.EnterF1();
        TH?.StopAll();
        if (GrandpaBed != null) GrandpaBed.SetActive(false);
        if (ShotgunGrandpaBed != null) ShotgunGrandpaBed.SetActive(false);
        GameHUDController.Instance?.SetGrannyGoneText("");
        GameHUDController.Instance?.SetGrandpaGoneText("");
    }

    public void SpawnGranny()
    {
        bool enabled = GameSettingsKeys.GetBool(GameSettingsKeys.GrannyEnabled, true);
        if (GrannyStuff != null) GrannyStuff.SetActive(enabled);
        if (Granny == null) return;
        Granny.SetActive(enabled);
        if (!enabled) return;

        // Scene.unity markers: Pos3 = Ground Floor (Floor1), Pos2 = 2nd Floor, Pos1 = 3rd Floor, Pos4 = Cellar/Basement
        Transform sp = Pos3Granny != null ? Pos3Granny : Pos1Granny;
        if (SpawnCheck != null)
        {
            if (SpawnCheck.Floor1 && Pos3Granny != null) sp = Pos3Granny;
            else if (SpawnCheck.Floor2 && Pos2Granny != null) sp = Pos2Granny;
            else if (SpawnCheck.Floor3 && Pos1Granny != null) sp = Pos1Granny;
            else if (SpawnCheck.Cellar && Pos4Granny != null) sp = Pos4Granny;
        }
        if (sp != null)
        {
            Vector3 targetPos = sp.position;
            if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                targetPos = hit.position;
            Granny.transform.position = targetPos;
            Granny.transform.rotation = sp.rotation;
            var agent = Granny.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                if (!agent.enabled) agent.enabled = true;
                if (agent.isOnNavMesh) agent.Warp(targetPos);
            }
        }
        var ai = Granny.GetComponent<AI_Granny>();
        if (ai != null)
        {
            ai.enabled = true;
            ai.ResetAIDecision();
        }
    }

    public void SpawnGrandpa()
    {
        bool enabled = GameSettingsKeys.GetBool(GameSettingsKeys.GrandpaEnabled, true);
        if (GrandpaStuff != null) GrandpaStuff.SetActive(enabled);
        if (Grandpa == null) return;
        Grandpa.SetActive(enabled);
        if (!enabled) return;

        // Scene.unity markers: Pos3 = Ground Floor (Floor1), Pos2 = 2nd Floor, Pos1 = 3rd Floor, Pos4 = Cellar/Basement
        Transform sp = Pos3Grandpa != null ? Pos3Grandpa : Pos1Grandpa;
        if (SpawnCheck != null)
        {
            if (SpawnCheck.Floor1 && Pos3Grandpa != null) sp = Pos3Grandpa;
            else if (SpawnCheck.Floor2 && Pos2Grandpa != null) sp = Pos2Grandpa;
            else if (SpawnCheck.Floor3 && Pos1Grandpa != null) sp = Pos1Grandpa;
            else if (SpawnCheck.Cellar && Pos4Grandpa != null) sp = Pos4Grandpa;
        }
        if (sp != null)
        {
            Vector3 targetPos = sp.position;
            if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                targetPos = hit.position;
            Grandpa.transform.position = targetPos;
            Grandpa.transform.rotation = sp.rotation;
            var agent = Grandpa.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                if (!agent.enabled) agent.enabled = true;
                if (agent.isOnNavMesh) agent.Warp(targetPos);
            }
        }
        var ai = Grandpa.GetComponent<AI_Grandpa>();
        if (ai != null)
        {
            ai.enabled = true;
            ai.ResetAIDecision();
        }
    }

    public void GrandpaySleep(int SpotChoosen)
    {
        if (GrandpaBed == null) return;
        if (Grandpa != null) Grandpa.SetActive(false);

        Transform spot = SpotChoosen switch
        {
            1 => Bedroom1Spot,
            2 => Bedroom2Spot,
            _ => CouchSpot
        };
        Transform gun = SpotChoosen switch
        {
            1 => ShotgunBedSpot_1,
            2 => ShotgunBedSpot_2,
            _ => ShotgunCouchSpot
        };

        if (spot != null)
        {
            GrandpaBed.transform.position = spot.position;
            GrandpaBed.transform.rotation = spot.rotation;
            if (gun != null && ShotgunGrandpaBed != null)
            {
                ShotgunGrandpaBed.transform.position = gun.position;
                ShotgunGrandpaBed.transform.rotation = gun.rotation;
            }
        }

        TimerInBed = 0f;
        GrandpaBed.SetActive(true);
    }

    public void SlendrinaSpawn()
    {
        bool enabled = GameSettingsKeys.GetBool(GameSettingsKeys.SlendrinaEnabled, true);
        if (Slendrina == null) return;
        Slendrina.SetActive(enabled);
        if (enabled)
        {
            if (SlendrinaStartPos != null)
            {
                Slendrina.transform.position = SlendrinaStartPos.position;
                Slendrina.transform.rotation = SlendrinaStartPos.rotation;
            }
            Slendrina.GetComponent<AI_Slendrina>()?.EnemySpawn();
        }
    }
}
