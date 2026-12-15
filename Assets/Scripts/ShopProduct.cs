using UnityEngine;
using Granny3OSP.UI;

public class ShopProduct : MonoBehaviour
{
    public string NameProduct;
    public float Price;
    public GameObject OptionPurchased;
    public GameObject PurchasedText;
    public AudioSource BuySound;
    public GameObject TextNotEnough;

    private void Start()
    {
        RefreshState();
    }

    public void RefreshState()
    {
        bool unlocked = !string.IsNullOrEmpty(NameProduct) && GameSettingsKeys.GetBool(NameProduct, false);
        if (PurchasedText != null) PurchasedText.SetActive(unlocked);
        if (OptionPurchased != null) OptionPurchased.SetActive(unlocked);
    }

    public void AttemptBuyProduct()
    {
        if (string.IsNullOrEmpty(NameProduct)) return;
        if (GameSettingsKeys.GetBool(NameProduct, false)) return;

        int coins = PlayerPrefs.GetInt(GameSettingsKeys.Coins, 0);
        int cost = Mathf.RoundToInt(Price);
        if (coins < cost)
        {
            MenuUIController.Instance?.ShowNotEnoughCoinsWarning();
            return;
        }

        PlayerPrefs.SetInt(GameSettingsKeys.Coins, coins - cost);
        GameSettingsKeys.SetBool(NameProduct, true);
        PlayerPrefs.Save();

        if (BuySound != null) BuySound.Play();
        RefreshState();
        MenuUIController.Instance?.RefreshAllFromPrefs();
    }
}
