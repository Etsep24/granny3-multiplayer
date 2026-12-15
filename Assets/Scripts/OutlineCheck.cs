using UnityEngine;

public class OutlineCheck : MonoBehaviour
{
    public string StringSpark;
    public bool CaseLet;

    private void Start()
    {
        bool outlinesOn = PlayerPrefs.GetInt(GameSettingsKeys.Outlines, 5) > 0;
        var outline = GetComponent<Outline>();
        if (outline != null)
            outline.enabled = outlinesOn;

        if (!string.IsNullOrEmpty(StringSpark))
        {
            Transform spark = transform.Find(StringSpark);
            if (spark != null)
                spark.gameObject.SetActive(outlinesOn || CaseLet);
        }
    }
}
