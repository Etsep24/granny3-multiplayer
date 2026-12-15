using UnityEngine;

public class BGManager : MonoBehaviour
{
    public GameObject MusicG;
    public AudioSource Outside;
    public AudioSource House;
    public AudioSource Facility;
    public AudioSource HouseMusic;
    public AudioSource ChaseNormal;
    public bool CanFade = true;
    public bool InHouse = true;
    public bool InOutside;
    public bool InFacility;
    public float Speed = 1.5f;
    public float MaxHouse = 0.6f;
    public float MaxOutside = 0.6f;
    public float MaxFacility = 0.6f;
    public float MaxHouseMusic = 0.45f;
    public bool GrannyHunting;
    public float MaxGranny = 0.8f;
    public float FadeBackBG = 1.5f;
    public float SpeedChaseFade = 2.5f;

    private void Start()
    {
        bool musicOn = GameSettingsKeys.GetBool(GameSettingsKeys.MusicEnabled, true);
        if (HouseMusic != null) HouseMusic.mute = !musicOn;
        if (ChaseNormal != null) ChaseNormal.mute = !musicOn;
    }

    private void Update()
    {
        if (!CanFade) return;

        bool musicOn = GameSettingsKeys.GetBool(GameSettingsKeys.MusicEnabled, true);

        if (House != null)
            House.volume = Mathf.MoveTowards(House.volume, InHouse ? MaxHouse : 0f, Time.deltaTime * Speed);
        if (Outside != null)
            Outside.volume = Mathf.MoveTowards(Outside.volume, InOutside ? MaxOutside : 0f, Time.deltaTime * Speed);
        if (Facility != null)
            Facility.volume = Mathf.MoveTowards(Facility.volume, InFacility ? MaxFacility : 0f, Time.deltaTime * Speed);

        if (HouseMusic != null)
        {
            HouseMusic.mute = !musicOn;
            float targetHM = (musicOn && !GrannyHunting) ? MaxHouseMusic : 0f;
            HouseMusic.volume = Mathf.MoveTowards(HouseMusic.volume, targetHM, Time.deltaTime * FadeBackBG);
        }

        if (ChaseNormal != null)
        {
            ChaseNormal.mute = !musicOn;
            float targetChase = (musicOn && GrannyHunting) ? MaxGranny : 0f;
            ChaseNormal.volume = Mathf.MoveTowards(ChaseNormal.volume, targetChase, Time.deltaTime * SpeedChaseFade);
        }
    }
}
