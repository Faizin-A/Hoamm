using UnityEngine;
using TMPro;                          // TextMeshPro, dipakai untuk teks UI
using MoreMountains.InventoryEngine;  // library inventory milik template (class Inventory)

// KeyCounterUI = menghitung kunci di inventory lalu menampilkannya sebagai teks "x/10".
// Script ExitDoor membaca status AllKeysCollected dari script ini.
public class KeyCounterUI : MonoBehaviour
{
    public Inventory inventory;       // drag KoalaMainInventory (tempat kunci hasil drop ninja disimpan)
    public string keyItemID = "";     // isi sesuai Item ID dari langkah 1 (KoalaMetalKey). Kalau salah, hasilnya selalu 0
    public int keysNeeded = 10;       // jumlah kunci yang dibutuhkan untuk membuka pintu
    public TextMeshProUGUI label;     // drag teks UI yang menampilkan hitungan

    // Property: bisa dibaca script lain (get publik), tapi hanya bisa diubah dari dalam script ini (private set).
    public int KeysCollected { get; private set; }
    // Property hasil hitung otomatis (=>): benar kalau jumlah kunci sudah mencapai kebutuhan.
    public bool AllKeysCollected => KeysCollected >= keysNeeded;

    // Update dipanggil otomatis oleh Unity setiap frame, jadi hitungan selalu terbarui.
    void Update()
    {
        if (inventory == null) return;                          // pengaman: inventory belum diisi di Inspector
        KeysCollected = inventory.GetQuantity(keyItemID);       // tanya inventory: ada berapa item dengan ID ini
        if (label != null)
            label.text = KeysCollected + "/" + keysNeeded;      // tulis ke layar, contoh "3/10"
    }
}
