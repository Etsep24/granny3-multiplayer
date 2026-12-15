using UnityEngine;

public class ClosetUnhid : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public bool Hid;

    private void Start()
    {
        if (PlayerStatus == null) PlayerStatus = Object.FindFirstObjectByType<PlayerStatus>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (PlayerStatus != null)
        {
            PlayerStatus.HidingInClosets = true;
            PlayerStatus.HidingFromHouseEnemy = true;
        }
        Hid = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        Hid = false;
        if (PlayerStatus != null)
        {
            PlayerStatus.HidingInClosets = false;
            PlayerStatus.HidingFromHouseEnemy = PlayerStatus.HidingUnderThings ||
                PlayerStatus.InBed1 || PlayerStatus.InBed2 || PlayerStatus.InBed3;
        }
    }
}
