using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TMP_Text moneyText;
    private int money;

    void Awake() { Instance = this; }
    void Start() { UpdateUI(); }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = "$" + money;
    }
}