using System.Collections.Generic;
using UnityEngine;
using Granny3OSP.UI;

public class Inventory : MonoBehaviour
{
    [Header("Components")]
    public List<ItemDefs> ItemDefs = new List<ItemDefs>();
    public AudioSource Audio;
    public float mainDropSpeed = 3.5f;

    public string CurrentHeldItem { get; private set; }
    private GameObject _worldSourceObject;

    private void Start()
    {
        foreach (var def in ItemDefs)
        {
            if (def != null && def.handObject != null)
                def.handObject.SetActive(false);
        }
        GameHUDController.Instance?.SetDropPrompt(false);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        GameHUDController.Instance?.SetDropPrompt(!string.IsNullOrEmpty(CurrentHeldItem));
    }

    public void PickupItem(string itemName)
    {
        PickupItem(itemName, null);
    }

    public void PickupItem(string itemName, GameObject worldObject)
    {
        ItemDefs def = GetItemDefByName(itemName);
        if (def == null) return;

        if (!string.IsNullOrEmpty(CurrentHeldItem))
            DropLogic();

        CurrentHeldItem = def.itemName;
        _worldSourceObject = worldObject;
        if (worldObject != null)
            worldObject.SetActive(false);

        if (def.handObject != null)
            def.handObject.SetActive(true);

        if (Audio != null && def.pickAudioClip != null)
            Audio.PlayOneShot(def.pickAudioClip);

        if (string.Equals(CurrentHeldItem, "Teddy", System.StringComparison.OrdinalIgnoreCase))
        {
            var th = Object.FindFirstObjectByType<TeddyHunt>();
            if (th != null) { th.AlreadyHunted = true; th.NeedPlay = true; }
        }

        GameHUDController.Instance?.SetDropPrompt(true);
    }

    public ItemDefs GetItemDefByName(string itemName)
    {
        if (string.IsNullOrEmpty(itemName) || ItemDefs == null) return null;
        for (int i = 0; i < ItemDefs.Count; i++)
        {
            var d = ItemDefs[i];
            if (d != null && string.Equals(d.itemName, itemName, System.StringComparison.OrdinalIgnoreCase))
                return d;
        }
        return null;
    }

    public ItemDefs GetItem(string itemName) => GetItemDefByName(itemName);

    public bool IsHolding(string itemName)
    {
        return !string.IsNullOrEmpty(CurrentHeldItem) &&
               string.Equals(CurrentHeldItem, itemName, System.StringComparison.OrdinalIgnoreCase);
    }

    public void ConsumeHeldItem()
    {
        if (string.IsNullOrEmpty(CurrentHeldItem)) return;
        ItemDefs def = GetItemDefByName(CurrentHeldItem);
        if (def != null && def.handObject != null)
            def.handObject.SetActive(false);

        if (string.Equals(CurrentHeldItem, "Teddy", System.StringComparison.OrdinalIgnoreCase))
        {
            Object.FindFirstObjectByType<TeddyHunt>()?.StopAll();
        }

        CurrentHeldItem = null;
        _worldSourceObject = null;
        GameHUDController.Instance?.SetDropPrompt(false);
    }

    public void DropLogic()
    {
        if (string.IsNullOrEmpty(CurrentHeldItem)) return;

        ItemDefs def = GetItemDefByName(CurrentHeldItem);
        if (def != null)
        {
            if (def.handObject != null)
                def.handObject.SetActive(false);

            Vector3 spawnPos = def.dropPoint != null
                ? def.dropPoint.position
                : (Camera.main != null ? Camera.main.transform.position + Camera.main.transform.forward * 0.7f : transform.position);
            Quaternion spawnRot = def.dropPoint != null ? def.dropPoint.rotation : Quaternion.identity;
            Vector3 forward = Camera.main != null ? Camera.main.transform.forward : transform.forward;

            GameObject dropped = null;
            if (_worldSourceObject != null)
            {
                _worldSourceObject.transform.position = spawnPos;
                _worldSourceObject.transform.rotation = spawnRot;
                _worldSourceObject.SetActive(true);
                dropped = _worldSourceObject;
            }
            else if (def.dropPrefabObject != null)
            {
                dropped = Instantiate(def.dropPrefabObject, spawnPos, spawnRot);
            }

            if (dropped != null)
            {
                EnsureDropSoundTrigger(dropped, def);
                var rb = dropped.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.linearVelocity = Vector3.zero;
                    rb.AddForce(forward * mainDropSpeed, ForceMode.Impulse);
                }
            }
        }

        if (string.Equals(CurrentHeldItem, "Teddy", System.StringComparison.OrdinalIgnoreCase))
        {
            Object.FindFirstObjectByType<TeddyHunt>()?.StopAll();
        }

        CurrentHeldItem = null;
        _worldSourceObject = null;
        GameHUDController.Instance?.SetDropPrompt(false);
    }

    private static void EnsureDropSoundTrigger(GameObject dropped, ItemDefs def)
    {
        if (dropped == null) return;

        foreach (var sfx in dropped.GetComponentsInChildren<EnableSFX>(true))
            sfx.EnableDropSound();

        var st = dropped.GetComponentInChildren<SoundTrigger>(true);
        if (st == null && def != null && def.dropPrefabObject != null)
        {
            var prefabTrigger = def.dropPrefabObject.GetComponentInChildren<SoundTrigger>(true);
            if (prefabTrigger != null)
            {
                var clone = Instantiate(prefabTrigger.gameObject, dropped.transform, false);
                clone.name = prefabTrigger.gameObject.name;
                st = clone.GetComponent<SoundTrigger>();
            }
        }

        if (st != null)
        {
            st.gameObject.SetActive(true);
            st.enabled = true;
            st.Stopped = false;
            var col = st.GetComponent<Collider>();
            if (col != null) col.enabled = true;
            var src = st.GetComponent<AudioSource>();
            if (src != null && src.volume <= 0f) src.volume = 1f;
        }
    }
}
