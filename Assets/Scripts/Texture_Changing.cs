using UnityEngine;

public class Texture_Changing : MonoBehaviour
{
    public Material Material;
    public Texture Default;
    public Texture DefaultNM;

    private void Start()
    {
        ApplyTexture();
    }

    private void Update()
    {
    }

    private void ApplyTexture()
    {
        if (Material == null) return;
        bool nm = GameSettingsKeys.GetBool(GameSettingsKeys.NightmareMode, false);
        Texture tex = nm && DefaultNM != null ? DefaultNM : Default;
        if (tex != null)
        {
            Material.mainTexture = tex;
            if (Material.HasProperty("_EmissionMap") && Material.GetTexture("_EmissionMap") != null)
                Material.SetTexture("_EmissionMap", tex);
        }
    }
}
