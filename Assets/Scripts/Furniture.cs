using UnityEngine;

public class Furniture : MonoBehaviour
{
    public FurnitureUnit[] FurnitureUnits;

    private void Start()
    {
        if (FurnitureUnits == null || FurnitureUnits.Length == 0)
            FurnitureUnits = GetComponentsInChildren<FurnitureUnit>(true);
    }

    public void CleanUp()
    {
        if (FurnitureUnits == null) return;
        foreach (var unit in FurnitureUnits)
        {
            if (unit != null) unit.CleanUpFurniture();
        }
    }
}
