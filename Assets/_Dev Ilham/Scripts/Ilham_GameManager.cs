using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class GameManager : MonoBehaviour
{
[System.Serializable]
public class ChanceUpgrade
{
    public string label = "Bottle";
    public int trashIndex = 1;          // urutan di array Trash Prefabs (0 = kaleng)
    public int baseCost = 20;
    public float costMultiplier = 1.5f;
    public int percentPerLevel = 10;    // tambahan peluang tiap level
    public int maxLevel = 5;
    public TMP_Text text;
    public Button button;               // opsional

    [HideInInspector] public int level;

    public int Percent => level * percentPerLevel;
    public bool IsMax => level >= maxLevel;
    public int Cost => Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, level));
}
    public static GameManager Instance;

    [Header("UI")]
    public TMP_Text moneyText;
    public TMP_Text upgradeText;
    public Button upgradeButton;
    
    [Header("Efek")]
    public Transform trashBin;
    [Header("Suara")]
    public AudioClip upgradeSound;

    [Header("Upgrade damage")]
    public int baseCost = 20;
    public float costMultiplier = 1.5f;
    public int damagePerLevel = 1;
    public int maxLevel = 10;
    [Header("Upgrade kapasitas meja")]
    public int startCapacity = 5;
    public int capacityPerLevel = 5;
    public int capacityBaseCost = 30;
    public float capacityCostMultiplier = 1.5f;
    public int capacityMaxLevel = 10;
    public TMP_Text capacityText;
    public Button capacityButton;

    int capacityLevel;
    public int MaxTrash => startCapacity + capacityLevel * capacityPerLevel;
    int CapacityCost => Mathf.RoundToInt(capacityBaseCost * Mathf.Pow(capacityCostMultiplier, capacityLevel));
    bool IsCapacityMax => capacityLevel >= capacityMaxLevel;

    [Header("Upgrade peluang variasi sampah")]
    public ChanceUpgrade[] chanceUpgrades;

    int money = 10000;
    int damageLevel;

    public int Damage => 1 + damageLevel * damagePerLevel;
    int UpgradeCost => Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, damageLevel));
    bool IsMaxLevel => damageLevel >= maxLevel;

    void Awake() { Instance = this; }
    void Start() { UpdateUI(); }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    public void BuyDamageUpgrade()
    {
        if (IsMaxLevel) return;
        int cost = UpgradeCost;
        if (money < cost) return;

        money -= cost;
        damageLevel++;
        Ilham_AudioManager.Sfx(upgradeSound);
        UpdateUI();
        CheckEnding();
    }

    // dipanggil tombol; i = nomor di daftar Chance Upgrades (0, 1, ...)
    public void BuyChanceUpgrade(int i)
    {
        if (chanceUpgrades == null || i < 0 || i >= chanceUpgrades.Length) return;

        ChanceUpgrade u = chanceUpgrades[i];
        if (u.IsMax) return;

        int cost = u.Cost;
        if (money < cost) return;

        money -= cost;
        u.level++;
        Ilham_AudioManager.Sfx(upgradeSound);
        UpdateUI();
        CheckEnding();
    }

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

    // dipanggil spawner: mengembalikan nomor prefab yang akan keluar
    public int PickTrashIndex(int prefabCount)
    {
        float[] weight = new float[prefabCount];
        float rare = 0f;

        foreach (ChanceUpgrade u in chanceUpgrades)
        {
            if (u.trashIndex > 0 && u.trashIndex < prefabCount)
            {
                weight[u.trashIndex] += u.Percent;
                rare += u.Percent;
            }
        }

        weight[0] = Mathf.Max(0f, 100f - rare);   // sisa peluang = kaleng

        float total = 0f;
        foreach (float w in weight) total += w;
        if (total <= 0f) return 0;

        float roll = Random.value * total;
        for (int i = 0; i < weight.Length; i++)
        {
            if (roll < weight[i]) return i;
            roll -= weight[i];
        }
        return 0;
    }

    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = "$" + money;

        if (upgradeText != null)
            upgradeText.text = IsMaxLevel
                ? "Damage Lv." + damageLevel + " (MAX)"
                : "Damage Lv." + damageLevel + "\nUpgrade: $" + UpgradeCost;

        if (upgradeButton != null)
            upgradeButton.interactable = !IsMaxLevel && money >= UpgradeCost;

        if (chanceUpgrades == null) return;
        foreach (ChanceUpgrade u in chanceUpgrades)
        {
            if (u.text != null)
                u.text.text = u.IsMax
                    ? u.label + " " + u.Percent + "% (MAX)"
                    : u.label + " " + u.Percent + "%\nUpgrade: $" + u.Cost;

            if (u.button != null)
                u.button.interactable = !u.IsMax && money >= u.Cost;
        }
        if (capacityText != null)
            capacityText.text = IsCapacityMax
                ? "Meja " + MaxTrash + " (MAX)"
                : "Meja " + MaxTrash + "\nUpgrade: $" + CapacityCost;

        if (capacityButton != null)
            capacityButton.interactable = !IsCapacityMax && money >= CapacityCost;
    }

    bool endingShown;

    bool AllUpgradesDone()
    {
        if (!IsMaxLevel || !IsCapacityMax) return false;
        if (chanceUpgrades != null)
            foreach (ChanceUpgrade u in chanceUpgrades)
                if (!u.IsMax) return false;
        return true;
    }

    void CheckEnding()
    {
        if (endingShown || !AllUpgradesDone()) return;
        endingShown = true;   // hanya muncul satu kali
        if (Ilham_MenuManager.Instance != null) Ilham_MenuManager.Instance.ShowEnding();
    }
}