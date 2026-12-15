using UnityEngine;

public class AchievementUnit : MonoBehaviour
{
    public string saveAchievement;

    public bool IsUnlocked()
    {
        return !string.IsNullOrEmpty(saveAchievement) && GameSettingsKeys.GetBool(saveAchievement, false);
    }

    public static void Unlock(string key)
    {
        if (string.IsNullOrEmpty(key)) return;
        if (!GameSettingsKeys.GetBool(key, false))
        {
            GameSettingsKeys.SetBool(key, true);
            PlayerPrefs.Save();
        }
    }
}
