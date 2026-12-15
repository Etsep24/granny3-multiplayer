using UnityEngine;

public class PlankRoof : MonoBehaviour
{
    public GameObject brokenPlanks;

    public void BreakUp()
    {
        if (brokenPlanks != null) brokenPlanks.SetActive(true);
        gameObject.SetActive(false);
    }
}
