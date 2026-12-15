using UnityEngine;

public class HideCloset : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public ClosetUnhid UnHidScript;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (PlayerStatus != null)
        {
            PlayerStatus.HidingInClosets = true;
            PlayerStatus.HidingFromHouseEnemy = true;
        }
        if (UnHidScript != null) UnHidScript.Hid = true;
    }
}
