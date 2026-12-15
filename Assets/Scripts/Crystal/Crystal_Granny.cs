using UnityEngine;

public class Crystal_Granny : MonoBehaviour
{
    public GameObject bat;

    private void Start()
    {
        if (bat != null) bat.SetActive(true);
    }
}
