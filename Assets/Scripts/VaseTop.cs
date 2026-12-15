using UnityEngine;

public class VaseTop : MonoBehaviour
{
    public bool didIt;
    public string nameVase;
    public string otherVaseName;
    public VaseTop[] vts;

    private void OnTriggerEnter(Collider other)
    {
        if (didIt) return;
        if (!string.IsNullOrEmpty(nameVase) &&
            other.gameObject.name.IndexOf(nameVase, System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            didIt = true;
            var disk = Object.FindFirstObjectByType<DiskLogic>();
            if (disk != null)
            {
                bool isGrandpa = nameVase.IndexOf("Grandpa", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 nameVase.IndexOf("Vase2", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (isGrandpa) disk.vaseGrandpaFilled = true;
                else disk.vaseGrannyFilled = true;
            }
        }
    }
}
