using UnityEngine;

public class Crystal_Grandpa : MonoBehaviour
{
    public GameObject EC;
    public GameObject Shotgun;

    private void Start()
    {
        if (Shotgun != null) Shotgun.SetActive(false);
    }
}
