using System.Collections;
using UnityEngine;

public class WindowJumping : MonoBehaviour
{
    public bool IsJumping;
    public float Timer1 = 1.6f;
    public GameObject Player;
    public Animation CamGoOutside;
    public GameObject Camera;
    public GameObject CamPivot;
    public Transform PosOutside;
    public GameObject windowOld;
    public GameObject windowBroken;
    public bool canJump;
    public GameObject climbSFX;
    public GameObject crowBar;
    public bool initiatedEvent;
    public GameObject navObstacle;
    public DoorLogic DLSubwayDoor;
    public GameObject windowCollision;

    private void Start()
    {
    }

    private void Update()
    {
    }

    public void DestroyWindow()
    {
        if (initiatedEvent) return;
        initiatedEvent = true;
        canJump = true;
        if (windowOld != null) windowOld.SetActive(false);
        if (windowBroken != null) windowBroken.SetActive(true);
        if (navObstacle != null) navObstacle.SetActive(false);
    }

    public void JumpInside()
    {
        if (!canJump || IsJumping) return;
        IsJumping = true;
        StartCoroutine(GoingInside());
    }

    private IEnumerator GoingInside()
    {
        if (climbSFX != null) climbSFX.SetActive(true);
        var fps = Player != null ? Player.GetComponent<MobileFPS>() : null;
        if (fps != null) fps.AbleToMove = false;

        if (CamGoOutside != null)
            CamGoOutside.Play();

        yield return new WaitForSeconds(Mathf.Max(0.4f, Timer1));

        if (Player != null && PosOutside != null)
        {
            var cc = Player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            Player.transform.position = PosOutside.position;
            if (cc != null) cc.enabled = true;
        }

        if (fps != null) fps.AbleToMove = true;
        if (climbSFX != null) climbSFX.SetActive(false);
        IsJumping = false;
    }
}
