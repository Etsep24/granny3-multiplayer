using UnityEngine;

public class LocationSpawnChange : MonoBehaviour
{
    public HE_Spawn HE;
    public float LocationPoint;

    private void OnTriggerStay(Collider other)
    {
        if (HE == null || !other.CompareTag("Player")) return;
        int pt = Mathf.RoundToInt(LocationPoint);
        switch (pt)
        {
            case 0: HE.EnterCellar(); break;
            case 1: HE.EnterF1(); break;
            case 2: HE.EnterF2(); break;
            case 3: HE.EnterF3(); break;
        }
    }
}
