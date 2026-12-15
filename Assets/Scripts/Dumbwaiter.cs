using System.Collections;
using UnityEngine;

public class Dumbwaiter : MonoBehaviour
{
    public bool above = true;
    public bool travelling;
    public Animation dumbwaiterAnim;
    public BoxCollider[] buttons;
    public GameObject soundTravelLoop;
    public GameObject player;

    private Transform _originalParent;

    private void Start()
    {
        if (dumbwaiterAnim == null) dumbwaiterAnim = GetComponent<Animation>();
    }

    private void Update()
    {
    }

    public void ElevatorMovementStart()
    {
        if (travelling) return;
        travelling = true;
        string clip = above ? "MathissNer" : "MathissUpp";
        above = !above;
        StartCoroutine(TimerElevatorMovement(clip));
    }

    private IEnumerator TimerElevatorMovement(string anim)
    {
        if (buttons != null)
            foreach (var b in buttons) if (b != null) b.enabled = false;

        if (soundTravelLoop != null) soundTravelLoop.SetActive(true);
        if (dumbwaiterAnim != null && dumbwaiterAnim.GetClip(anim) != null)
        {
            dumbwaiterAnim.Play(anim);
            yield return new WaitForSeconds(dumbwaiterAnim.GetClip(anim).length);
        }
        else
        {
            yield return new WaitForSeconds(3f);
        }

        DisableTravel();
    }

    public void DisableTravel()
    {
        travelling = false;
        if (soundTravelLoop != null) soundTravelLoop.SetActive(false);
        if (buttons != null)
            foreach (var b in buttons) if (b != null) b.enabled = true;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.gameObject;
            if (travelling && player.transform.parent != transform)
            {
                _originalParent = player.transform.parent;
                player.transform.SetParent(transform);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && player != null && player.transform.parent == transform)
        {
            player.transform.SetParent(_originalParent);
        }
    }
}
