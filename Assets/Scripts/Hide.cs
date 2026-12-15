using UnityEngine;

public class Hide : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public bool RegularHide;
    public bool UnderStuffHide;
    public bool ClosetHiding;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;

    private void OnTriggerEnter(Collider other)
    {
        if (PlayerStatus == null || !other.CompareTag("Player")) return;
        if (UnderStuffHide) PlayerStatus.HidingUnderThings = true;
        if (ClosetHiding) PlayerStatus.HidingInClosets = true;
        if (RegularHide || UnderStuffHide || ClosetHiding)
            PlayerStatus.HidingFromHouseEnemy = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (PlayerStatus == null || !other.CompareTag("Player")) return;
        if (UnderStuffHide) PlayerStatus.HidingUnderThings = false;
        if (ClosetHiding) PlayerStatus.HidingInClosets = false;
        if (!PlayerStatus.HidingUnderThings && !PlayerStatus.HidingInClosets &&
            !PlayerStatus.InBed1 && !PlayerStatus.InBed2 && !PlayerStatus.InBed3)
            PlayerStatus.HidingFromHouseEnemy = false;
    }
}
