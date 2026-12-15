using System.Collections;
using UnityEngine;

public class R_Grandpa : MonoBehaviour
{
    public GameObject[] ObjectsDisable;
    public Renderer Skin;
    public Texture2D lavaGrandpa;
    public bool isLava;
    public Color GrandpaDarken = new Color(0.25f, 0.08f, 0.05f, 1f);
    public Color SkinC = Color.white;
    public float TimerFade = 0.6f;
    public float TimerGone = 6f;
    public bool Fadin;
    public GameObject EC;
    public GameObject Shotgun;

    private void Start()
    {
        if (isLava && Skin != null && lavaGrandpa != null)
        {
            Skin.material.mainTexture = lavaGrandpa;
            Skin.material.color = GrandpaDarken;
        }
        if (Shotgun != null) Shotgun.SetActive(false);
        StartCoroutine(TimerGo());
    }

    private void Update()
    {
        if (Fadin && Skin != null)
            Skin.material.color = Color.Lerp(Skin.material.color, GrandpaDarken, Time.deltaTime * TimerFade);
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
