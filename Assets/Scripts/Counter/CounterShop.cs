using UnityEngine;
using Granny3OSP.UI;

public class CounterShop : MonoBehaviour
{
    public float CurrentList = 1f;
    public GameObject NextB;
    public GameObject BackB;
    public GameObject L1;
    public GameObject L2;
    public GameObject Inventory;
    public GameObject[] DisableOnInventory;

    private void Start()
    {
        if (MenuUIController.Instance != null)
            MenuUIController.Instance.CounterShopRef = this;
        UpdatePageObjects();
    }

    public void Back()
    {
        CurrentList = Mathf.Max(1f, CurrentList - 1f);
        UpdatePageObjects();
    }

    public void Next()
    {
        CurrentList = Mathf.Min(2f, CurrentList + 1f);
        UpdatePageObjects();
    }

    private void UpdatePageObjects()
    {
        if (L1 != null) L1.SetActive(Mathf.RoundToInt(CurrentList) == 1);
        if (L2 != null) L2.SetActive(Mathf.RoundToInt(CurrentList) == 2);
        if (BackB != null) BackB.SetActive(CurrentList > 1f);
        if (NextB != null) NextB.SetActive(CurrentList < 2f);
    }
}
