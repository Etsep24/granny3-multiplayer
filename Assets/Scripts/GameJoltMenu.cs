using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class GameJoltMenu : MonoBehaviour
{
    public bool AvailableToTrophy = true;
    public bool sessionSynced;
    public string[] slingshotSkins;

    private void Start()
    {
        if (MenuUIController.Instance != null)
            MenuUIController.Instance.GameJoltRef = this;
        if (!string.IsNullOrEmpty(PlayerPrefs.GetString("GJ_Username", "")))
            sessionSynced = true;
    }

    public void SkinToCloud()
    {
        PlayerPrefs.Save();
    }

    private string KeyGrabTrophyID(int id)
    {
        return $"GJ_Trophy_{id}";
    }

    private IEnumerator AvailabilityGone()
    {
        AvailableToTrophy = false;
        yield return new WaitForSeconds(1f);
        AvailableToTrophy = true;
    }

    public void SignInStart()
    {
        sessionSynced = true;
    }

    public void UnlockTrophy(int t)
    {
        if (!AvailableToTrophy) return;
        GameSettingsKeys.SetBool(KeyGrabTrophyID(t), true);
        PlayerPrefs.Save();
        StartCoroutine(AvailabilityGone());
    }
}
