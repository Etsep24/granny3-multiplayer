using UnityEngine;
using Granny3OSP.UI;

public class Menu_Seed : MonoBehaviour
{
    public bool IsTypingSeed;
    public string SeedPrefKey = "GameSeed";
    public GameObject SavingOrNo;

    private void Start()
    {
        if (MenuUIController.Instance != null)
            MenuUIController.Instance.SeedRef = this;
    }

    public void BeginTypingSeed()
    {
        IsTypingSeed = true;
    }

    public void ExitTypingModeAndSave()
    {
        IsTypingSeed = false;
        PlayerPrefs.Save();
    }
}
