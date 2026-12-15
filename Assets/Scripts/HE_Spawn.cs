using UnityEngine;

public class HE_Spawn : MonoBehaviour
{
    public bool Cellar;
    public bool Floor1 = true;
    public bool Floor2;
    public bool Floor3;

    private void Awake()
    {
        EnterF1();
    }

    public void EnterF1()
    {
        Cellar = false; Floor1 = true; Floor2 = false; Floor3 = false;
    }

    public void EnterF2()
    {
        Cellar = false; Floor1 = false; Floor2 = true; Floor3 = false;
    }

    public void EnterF3()
    {
        Cellar = false; Floor1 = false; Floor2 = false; Floor3 = true;
    }

    public void EnterCellar()
    {
        Cellar = true; Floor1 = false; Floor2 = false; Floor3 = false;
    }
}
