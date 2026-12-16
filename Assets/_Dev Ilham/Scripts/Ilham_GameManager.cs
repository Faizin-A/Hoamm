using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Otak game: menyimpan uang, level upgrade, dan menentukan jenis sampah yang keluar.
// Juga memperbarui tampilan UI dan memicu layar ending saat semua upgrade selesai.
public class GameManager : MonoBehaviour
{
    // Data satu upgrade peluang sampah (misalnya Bottle atau Glass Bottle)
    [System.Serializable]
    public class ChanceUpgrade
    {
        public string label = "Bottle";
        public int trashIndex = 1;          // urutan di array Trash Prefabs (0 = kaleng)
        public int baseCost = 20;           // harga level pertama
        public float costMultiplier = 1.5f; // harga dikali ini tiap naik level
        public int percentPerLevel = 10;    // tambahan peluang tiap level
        public int maxLevel = 5;            // level maksimal
        public TMP_Text text;               // teks pada tombol upgrade
        public Button button;               // tombol upgrade (opsional)

        [HideInInspector] public int level; // level saat ini (tidak tampil di Inspector)

        public int Percent => level * percentPerLevel;    // peluang saat ini dalam persen
        public bool IsMax => level >= maxLevel;           // true jika sudah level maksimal
        public int Cost => Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, level));  // harga upgrade berikutnya
    }

    // Akses cepat dari script lain (misalnya GameManager.Instance.Damage)
    public static GameManager Instance;

    [Header("UI")]
    public TMP_Text moneyText;       // teks jumlah uang
    public TMP_Text upgradeText;     // teks tombol upgrade damage
    public Button upgradeButton;     // tombol upgrade damage

    [Header("Efek")]
    public Transform trashBin;       // titik tujuan partikel (mulut tong sampah)

    [Header("Suara")]
    public AudioClip upgradeSound;   // suara saat upgrade berhasil dibeli

    [Header("Upgrade damage")]
    public int baseCost = 20;              // harga upgrade damage level pertama
    public float costMultiplier = 1.5f;    // harga naik 1,5x tiap level
    public int damagePerLevel = 1;         // tambahan damage tiap level
    public int maxLevel = 10;              // level maksimal damage

    [Header("Upgrade kapasitas meja")]
    public int startCapacity = 5;              // kapasitas awal meja
    public int capacityPerLevel = 5;           // tambahan kapasitas tiap level
    public int capacityBaseCost = 30;          // harga level pertama
    public float capacityCostMultiplier = 1.5f;
    public int capacityMaxLevel = 10;
    public TMP_Text capacityText;              // teks tombol upgrade kapasitas
    public Button capacityButton;              // tombol upgrade kapasitas

    int capacityLevel;   // level kapasitas saat ini

    // Batas jumlah sampah di meja saat ini (dibaca oleh spawner)
    public int MaxTrash => startCapacity + capacityLevel * capacityPerLevel;

    // Harga upgrade kapasitas berikutnya
    int CapacityCost => Mathf.RoundToInt(capacityBaseCost * Mathf.Pow(capacityCostMultiplier, capacityLevel));

    bool IsCapacityMax => capacityLevel >= capacityMaxLevel;

    [Header("Upgrade peluang variasi sampah")]
    public ChanceUpgrade[] chanceUpgrades;   // daftar upgrade peluang (Bottle, Glass Bottle, ...)

    int money;         // uang pemain saat ini
    int damageLevel;   // level damage saat ini

    // Damage per ketukan: 1 di awal, naik tiap level
    public int Damage => 1 + damageLevel * damagePerLevel;

    // Harga upgrade damage berikutnya
    int UpgradeCost => Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, damageLevel));

    bool IsMaxLevel => damageLevel >= maxLevel;

    void Awake() { Instance = this; }    // daftarkan diri sebagai Instance
    void Start() { UpdateUI(); }         // tampilkan UI awal

    // Menambah uang (dipanggil saat sampah hancur)
    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    // Tombol upgrade damage
    public void BuyDamageUpgrade()
    {
        if (IsMaxLevel) return;           // sudah maksimal
        int cost = UpgradeCost;
        if (money < cost) return;         // uang kurang

        money -= cost;                    // bayar
        damageLevel++;                    // naik level
        Ilham_AudioManager.Sfx(upgradeSound);
        UpdateUI();
        CheckEnding();                    // cek apakah semua upgrade sudah selesai
    }

    // Tombol upgrade peluang; i = nomor di daftar Chance Upgrades (0, 1, ...)
    public void BuyChanceUpgrade(int i)
    {
        // pastikan nomor valid
        if (chanceUpgrades == null || i < 0 || i >= chanceUpgrades.Length) return;

        ChanceUpgrade u = chanceUpgrades[i];
        if (u.IsMax) return;              // sudah maksimal

        int cost = u.Cost;
        if (money < cost) return;         // uang kurang

        money -= cost;
        u.level++;
        Ilham_AudioManager.Sfx(upgradeSound);
        UpdateUI();
        CheckEnding();
    }

    // Tombol upgrade kapasitas meja
    public void BuyCapacityUpgrade()
    {
        if (IsCapacityMax) return;
        int cost = CapacityCost;
        if (money < cost) return;

        money -= cost;
        capacityLevel++;
        Ilham_AudioManager.Sfx(upgradeSound);
        UpdateUI();
        CheckEnding();
    }

    // Dipanggil spawner: mengundi dan mengembalikan nomor prefab sampah yang akan keluar
    public int PickTrashIndex(int prefabCount)
    {
        float[] weight = new float[prefabCount];   // bobot peluang tiap jenis sampah
        float rare = 0f;                           // total peluang jenis selain kaleng

        // kumpulkan peluang dari tiap upgrade (Bottle, Glass Bottle, ...)
        foreach (ChanceUpgrade u in chanceUpgrades)
        {
            if (u.trashIndex > 0 && u.trashIndex < prefabCount)
            {
                weight[u.trashIndex] += u.Percent;
                rare += u.Percent;
            }
        }

        weight[0] = Mathf.Max(0f, 100f - rare);    // sisa peluang = kaleng

        // hitung total bobot
        float total = 0f;
        foreach (float w in weight) total += w;
        if (total <= 0f) return 0;

        // undi angka acak lalu cari jenis sampah yang "terkena" undian
        float roll = Random.value * total;
        for (int i = 0; i < weight.Length; i++)
        {
            if (roll < weight[i]) return i;
            roll -= weight[i];
        }
        return 0;                                  // cadangan jika undian tidak ketemu
    }

    // Memperbarui semua teks dan status tombol di layar
    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = "$" + money;

        // teks tombol damage: tampilkan MAX atau level + harga berikutnya
        if (upgradeText != null)
            upgradeText.text = IsMaxLevel
                ? "Damage Lv." + damageLevel + " (MAX)"
                : "Damage Lv." + damageLevel + "\nUpgrade: $" + UpgradeCost;

        // tombol damage aktif hanya jika belum MAX dan uang cukup
        if (upgradeButton != null)
            upgradeButton.interactable = !IsMaxLevel && money >= UpgradeCost;

        if (chanceUpgrades == null) return;

        // perbarui tiap tombol upgrade peluang
        foreach (ChanceUpgrade u in chanceUpgrades)
        {
            if (u.text != null)
                u.text.text = u.IsMax
                    ? u.label + " " + u.Percent + "% (MAX)"
                    : u.label + " " + u.Percent + "%\nUpgrade: $" + u.Cost;

            if (u.button != null)
                u.button.interactable = !u.IsMax && money >= u.Cost;
        }

        // teks dan tombol upgrade kapasitas meja
        if (capacityText != null)
            capacityText.text = IsCapacityMax
                ? "Meja " + MaxTrash + " (MAX)"
                : "Meja " + MaxTrash + "\nUpgrade: $" + CapacityCost;

        if (capacityButton != null)
            capacityButton.interactable = !IsCapacityMax && money >= CapacityCost;
    }

    bool endingShown;   // mencegah pop-up ending muncul lebih dari sekali

    // True jika semua upgrade (damage, kapasitas, dan semua peluang) sudah MAX
    bool AllUpgradesDone()
    {
        if (!IsMaxLevel || !IsCapacityMax) return false;
        if (chanceUpgrades != null)
            foreach (ChanceUpgrade u in chanceUpgrades)
                if (!u.IsMax) return false;
        return true;
    }

    // Dipanggil setelah tiap pembelian: munculkan ending jika semua upgrade selesai
    void CheckEnding()
    {
        if (endingShown || !AllUpgradesDone()) return;
        endingShown = true;   // hanya muncul satu kali
        if (Ilham_MenuManager.Instance != null) Ilham_MenuManager.Instance.ShowEnding();
    }
}