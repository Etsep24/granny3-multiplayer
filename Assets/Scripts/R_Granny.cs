using System.Collections;
using UnityEngine;

public class R_Granny : MonoBehaviour
{
    public GameObject[] ObjectsDisable;
    public Texture2D lavaGranny;
    public bool isLava;
    public Renderer Skin;
    public Renderer F1;
    public Renderer F2;
    public Color SkinC = Color.white;
    public Color GrannyDarken = new Color(0.25f, 0.08f, 0.05f, 1f);
    public Color FC = Color.white;
    public float TimerFade = 0.6f;
    public float TimerGone = 6f;
    public bool Fadin;
    public GameObject GrannyStuff;
    public GameObject PS;
    public GameObject EC;
    public GameObject slingWP;
    public GameObject bat;

    private void Start()
    {
        if (isLava && Skin != null && lavaGranny != null)
        {
            Skin.material.mainTexture = lavaGranny;
            Skin.material.color = GrannyDarken;
        }
        StartCoroutine(TimerGo());
    }

    private void Update()
    {
        if (!Fadin) return;

        if (Skin != null)
            Skin.material.color = Color.Lerp(Skin.material.color, GrannyDarken, Time.deltaTime * TimerFade);
        if (F1 != null)
            F1.material.color = Color.Lerp(F1.material.color, FC, Time.deltaTime * TimerFade);
        if (F2 != null)
            F2.material.color = Color.Lerp(F2.material.color, FC, Time.deltaTime * TimerFade);
    }

    private IEnumerator TimerGo()
    {
        yield return new WaitForSeconds(Mathf.Max(2f, TimerGone));
        Fadin = true;
        yield return new WaitForSeconds(2.5f);
        if (ObjectsDisable != null)
            foreach (var obj in ObjectsDisable)
                if (obj != null) obj.SetActive(false);
        gameObject.SetActive(false);
    }
}
