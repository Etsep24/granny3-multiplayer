using UnityEngine;

public class StoneHand : MonoBehaviour
{
    public MeshFilter mf;
    public Mesh stoneLava;
    public Mesh stoneIcy;
    public Mesh stoneMagenta;
    public Texture stoneLavaTexture;
    public Texture stoneIcyTexture;
    public Texture stoneMagentaTexture;

    private void Start()
    {
        if (mf == null) mf = GetComponent<MeshFilter>();
        var rend = GetComponent<Renderer>();
        string activeSkin = PlayerPrefs.GetString(GameSettingsKeys.ActiveSkin, "Default");
        int slingIdx = activeSkin == "Ice" ? 1 : (activeSkin == "Lava" ? 2 : (activeSkin == "Magenta" ? 3 : 0));

        if (slingIdx == 1 && stoneIcy != null)
        {
            if (mf != null) mf.sharedMesh = stoneIcy;
            if (rend != null && stoneIcyTexture != null) rend.material.mainTexture = stoneIcyTexture;
        }
        else if (slingIdx == 2 && stoneLava != null)
        {
            if (mf != null) mf.sharedMesh = stoneLava;
            if (rend != null && stoneLavaTexture != null) rend.material.mainTexture = stoneLavaTexture;
        }
        else if (slingIdx == 3 && stoneMagenta != null)
        {
            if (mf != null) mf.sharedMesh = stoneMagenta;
            if (rend != null && stoneMagentaTexture != null) rend.material.mainTexture = stoneMagentaTexture;
        }
    }
}
