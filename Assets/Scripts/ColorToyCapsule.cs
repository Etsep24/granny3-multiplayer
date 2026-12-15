using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class ColorToyCapsule : MonoBehaviour
{
    public struct Tier
    {
        public string name;
        public float chance;
        public string[] items;
    }

    public GameObject TextNotEnough;
    public Animation AnimatedToyCapsule;
    public GameObject InsertCoin;
    public GameObject BackB;
    public GameObject InvB;
    public GameObject slingshotFragment;
    public Renderer fragmentRenderer;
    public Texture2D Slingshot_Lava;
    public Texture2D Slingshot_Ice;
    public Texture2D Slingshot_Magenta;
    public bool GiveCoinBack;
    public GameObject slingshotOBJDisplay;
    public GameObject menuInventory;
    public GameJoltMenu gamejoltMenuCode;
    public Tier[] tiers;

    private bool _rolling;
    private string _pendingSkin = "Magenta";

    private void Start()
    {
        if (MenuUIController.Instance != null)
            MenuUIController.Instance.CapsuleRef = this;

        if (tiers == null || tiers.Length == 0)
        {
            tiers = new Tier[]
            {
                new Tier { name = "Magenta", chance = 0.5f, items = new[] { "Magenta" } },
                new Tier { name = "Ice", chance = 0.3f, items = new[] { "Ice" } },
                new Tier { name = "Lava", chance = 0.2f, items = new[] { "Lava" } }
            };
        }
        UpdateRarityUI();
    }

    public void UpdateRarityUI()
    {
        MenuUIController.Instance?.RefreshInventorySkinsUI();
    }

    public void AttemptInsertCoin()
    {
        if (_rolling) return;
        MenuUIController.Instance?.MainMenuRef?.OnClickSound();
        int coins = PlayerPrefs.GetInt(GameSettingsKeys.Coins, 0);
        if (coins < 1)
        {
            MenuUIController.Instance?.ShowNotEnoughCoinsWarning();
            return;
        }

        PlayerPrefs.SetInt(GameSettingsKeys.Coins, coins - 1);
        PlayerPrefs.Save();
        MenuUIController.Instance?.RefreshShopUI();

        _pendingSkin = PickRandomTierSkin();
        StartCoroutine(TimerToyCapsule());
    }

    private string PickRandomTierSkin()
    {
        float roll = Random.value;
        if (roll < 0.45f) return "Magenta";
        if (roll < 0.78f) return "Ice";
        return "Lava";
    }

    public bool IsTierFullyUnlocked(Tier tier)
    {
        string key = tier.name switch
        {
            "Lava" => GameSettingsKeys.SkinLavaOn,
            "Ice" => GameSettingsKeys.SkinIceOn,
            _ => GameSettingsKeys.SkinMagentaOn
        };
        return GameSettingsKeys.GetBool(key, false);
    }

    public float AdjustedChance(Tier tier) => tier.chance;
    public float ActiveChance() => 1f;

    public void UnlockCertainSkin()
    {
        string fragKey = _pendingSkin switch
        {
            "Lava" => GameSettingsKeys.SkinLavaFragments,
            "Ice" => GameSettingsKeys.SkinIceFragments,
            _ => GameSettingsKeys.SkinMagentaFragments
        };
        string unlockKey = _pendingSkin switch
        {
            "Lava" => GameSettingsKeys.SkinLavaOn,
            "Ice" => GameSettingsKeys.SkinIceOn,
            _ => GameSettingsKeys.SkinMagentaOn
        };

        int frags = PlayerPrefs.GetInt(fragKey, 0) + 1;
        PlayerPrefs.SetInt(fragKey, Mathf.Min(frags, 6));
        if (frags >= 6)
            GameSettingsKeys.SetBool(unlockKey, true);
        PlayerPrefs.Save();

        if (fragmentRenderer != null)
        {
            Texture2D tex = _pendingSkin switch
            {
                "Lava" => Slingshot_Lava,
                "Ice" => Slingshot_Ice,
                _ => Slingshot_Magenta
            };
            if (tex != null) fragmentRenderer.material.mainTexture = tex;
        }

        string label = frags >= 6 ? $"> {_pendingSkin} Slingshot Unlocked! <" : $"> {_pendingSkin} Fragment ({Mathf.Min(frags, 6)}/6) <";
        MenuUIController.Instance?.ShowCapsuleReward(label);
        UpdateRarityUI();
    }

    public void ApplySlingshotSkin(string item)
    {
        PlayerPrefs.SetString(GameSettingsKeys.ActiveSkin, item);
        PlayerPrefs.Save();
        if (MenuUIController.Instance != null && MenuUIController.Instance.MainMenuRef != null)
            MenuUIController.Instance.MainMenuRef.ApplyNightmareVisuals();
    }

    private IEnumerator TimerToyCapsule()
    {
        _rolling = true;
        if (AnimatedToyCapsule != null)
        {
            if (AnimatedToyCapsule.clip != null)
            {
                AnimatedToyCapsule.Play();
            }
            else
            {
                foreach (AnimationState st in AnimatedToyCapsule)
                {
                    AnimatedToyCapsule.Play(st.name);
                    break;
                }
            }
        }
        yield return new WaitForSeconds(1.5f);
        if (slingshotFragment != null) slingshotFragment.SetActive(true);
        UnlockCertainSkin();
        _rolling = false;
    }
}
