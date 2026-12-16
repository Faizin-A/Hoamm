using UnityEngine;
using TMPro;
using MoreMountains.InventoryEngine;

public class KeyCounterUI : MonoBehaviour
{
    public Inventory inventory;       // drag KoalaMainInventory
    public string keyItemID = "";     // isi sesuai Item ID dari langkah 1
    public int keysNeeded = 10;
    public TextMeshProUGUI label;

    public int KeysCollected { get; private set; }
    public bool AllKeysCollected => KeysCollected >= keysNeeded;

    void Update()
    {
        if (inventory == null) return;
        KeysCollected = inventory.GetQuantity(keyItemID);
        if (label != null)
            label.text = KeysCollected + "/" + keysNeeded;
    }
}