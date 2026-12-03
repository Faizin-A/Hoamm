using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public TMP_Text moneyText;
    public TMP_Text upgradeText;     // teks tombol upgrade damage
    public TMP_Text unlockText;      // teks tombol variasi sampah
    public Button upgradeButton;     // opsional
    public Button unlockButton;      // opsional

    [Header("Upgrade damage")]
    public int baseCost = 20;
    public float costMultiplier = 1.5f;
    public int damagePerLevel = 1;
    public int maxLevel = 10;

    [Header("Upgrade variasi sampah")]
    // harga membuka variasi ke-2, ke-3, dst. (jumlah isi = jumlah prefab - 1)
    public int[] unlockCosts = { 30, 100 };

    int money;
    int damageLevel;
    int unlockedTypes = 1;   // awalnya hanya variasi pertama (kaleng)

    public int Damage => 1 + damageLevel * damagePerLevel;
    public int UnlockedTypes => unlockedTypes;

    int UpgradeCost => Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, damageLevel));
    bool IsMaxLevel => damageLevel >= maxLevel;
    bool IsAllUnlocked => unlockedTypes - 1 >= unlockCosts.Length;

    void Awake() { Instance = this; }
    void Start() { UpdateUI(); }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    // tombol upgrade damage
    public void BuyDamageUpgrade()
    {
        if (IsMaxLevel) return;
        int cost = UpgradeCost;
        if (money < cost) return;

        money -= cost;
        damageLevel++;
        UpdateUI();
    }

    // tombol variasi sampah baru
    public void BuyTrashUnlock()
    {
        if (IsAllUnlocked) return;
        int cost = unlockCosts[unlockedTypes - 1];
        if (money < cost) return;

        money -= cost;
        unlockedTypes++;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = "$" + money;

        if (upgradeText != null)
            upgradeText.text = IsMaxLevel
                ? "Damage Lv." + damageLevel + " (MAX)"
                : "Damage Lv." + damageLevel + "\nUpgrade: $" + UpgradeCost;

        if (unlockText != null)
            unlockText.text = IsAllUnlocked
                ? "Semua sampah terbuka"
                : "Sampah baru\n$" + unlockCosts[unlockedTypes - 1];

        if (upgradeButton != null)
            upgradeButton.interactable = !IsMaxLevel && money >= UpgradeCost;

        if (unlockButton != null)
            unlockButton.interactable = !IsAllUnlocked && money >= unlockCosts[unlockedTypes - 1];
    }
}