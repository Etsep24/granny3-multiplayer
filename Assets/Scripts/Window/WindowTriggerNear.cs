using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class WindowTriggerNear : MonoBehaviour
{
    public WindowJumping WJ;

    private bool _inRange;

    private void Start()
    {
    }

    private void Update()
    {
    }

    private void OnTriggerStay(Collider other)
    {
        if (WJ == null || !WJ.canJump || WJ.IsJumping) return;
        if (!other.CompareTag("Player")) return;

        if (!_inRange)
        {
            _inRange = true;
            GameHUDController.Instance?.SetReticleState(false, false, true);
        }

        KeyCode key = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
        if (Input.GetKeyDown(key))
        {
            WJ.JumpInside();
            StartCoroutine(OffTrigger());
        }
    }

    private IEnumerator OffTrigger()
    {
        _inRange = false;
        GameHUDController.Instance?.SetReticleState(false, false, false);
        yield return new WaitForSeconds(1.5f);
    }
}
