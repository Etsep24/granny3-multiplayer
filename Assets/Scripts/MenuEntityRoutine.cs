using UnityEngine;

public class MenuEntityRoutine : MonoBehaviour
{
    public Transform Slendrina;
    public Transform[] TPPointsSlendrina;
    public float TimerSlendrina;
    public float TimerMaxSlendrinaTP = 5f;
    public Animation GrandpaAnim;
    public Animation GrannyAnim;
    public bool ShootStatus;
    public float TimerToShoot;
    public float TimerMaxShoot = 7f;
    public float TimerSearch;
    public float TimerMaxSearch = 4f;

    private void Start()
    {
        TimerMaxSlendrinaTP = TimerMaxSlendrinaTP > 0f ? TimerMaxSlendrinaTP : 5f;
        TimerMaxShoot = TimerMaxShoot > 0f ? TimerMaxShoot : 7f;
        TimerMaxSearch = TimerMaxSearch > 0f ? TimerMaxSearch : 4f;
    }

    private void Update()
    {
        if (Slendrina != null && TPPointsSlendrina != null && TPPointsSlendrina.Length > 0)
        {
            TimerSlendrina += Time.deltaTime;
            if (TimerSlendrina >= TimerMaxSlendrinaTP)
            {
                TimerSlendrina = 0f;
                Transform pt = TPPointsSlendrina[Random.Range(0, TPPointsSlendrina.Length)];
                if (pt != null)
                {
                    Slendrina.position = pt.position;
                    Slendrina.rotation = pt.rotation;
                }
            }
        }

        if (!ShootStatus)
        {
            TimerToShoot += Time.deltaTime;
            if (TimerToShoot >= TimerMaxShoot)
            {
                TimerToShoot = 0f;
                ShootStatus = true;
                if (GrandpaAnim != null && GrandpaAnim.GetClip("Grandpa_Shoot") != null)
                    GrandpaAnim.Play("Grandpa_Shoot");
            }
        }
        else
        {
            TimerSearch += Time.deltaTime;
            if (TimerSearch >= TimerMaxSearch)
            {
                TimerSearch = 0f;
                ShootStatus = false;
                if (GrandpaAnim != null && GrandpaAnim.GetClip("Grandpa_Idle") != null)
                    GrandpaAnim.Play("Grandpa_Idle");
            }
        }
    }

    public void WindInSearch()
    {
        ShootStatus = false;
        TimerSearch = 0f;
        if (GrandpaAnim != null && GrandpaAnim.GetClip("Grandpa_Idle") != null)
            GrandpaAnim.Play("Grandpa_Idle");
    }
}
