using UnityEngine;

public class ToggleOn_CertainColor : MonoBehaviour
{
    public string ItemColoredPref;
    public int PrefIntSpecific = 1;
    public string SpecificNameForColorPref;
    public Material slingshotMat;
    public Texture2D textureApplied;
    public bool allowNM;
    public Texture2D nightmareTexture;

    private void Start()
    {
        ApplyIfActive();
    }

    public void ApplyIfActive()
    {
        if (slingshotMat == null) return;
        string active = PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default");
        if (!string.IsNullOrEmpty(SpecificNameForColorPref) && SpecificNameForColorPref.Contains(active))
        {
            bool nm = allowNM && GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false);
            Texture2D tex = nm && nightmareTexture != null ? nightmareTexture : textureApplied;
            if (tex != null) slingshotMat.mainTexture = tex;
        }
    }
}
