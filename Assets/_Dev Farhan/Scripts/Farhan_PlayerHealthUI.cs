using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using MoreMountains.TopDownEngine;

public class Farhan_PlayerHealthUI : MonoBehaviour
{
    public Slider healthSlider;
    public Image sliderFill;
    public TMP_Text healthText;
    public GameObject gameOverPanel;
    public Color fullColor = Color.green;
    public Color lowColor = Color.red;
    public float gameOverDelay = 2f;
    public string menuScene = "MainMenu";

    private Health playerHealth;

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (playerHealth == null)
        {
            FindPlayerHealth();
            return;
        }

        float max = playerHealth.MaximumHealth;
        float ratio = max > 0f ? Mathf.Clamp01(playerHealth.CurrentHealth / max) : 0f;

        if (healthSlider != null) healthSlider.value = ratio;
        if (sliderFill != null) sliderFill.color = Color.Lerp(lowColor, fullColor, ratio);
        if (healthText != null)
            healthText.text = Mathf.CeilToInt(playerHealth.CurrentHealth) + " / " + Mathf.CeilToInt(max);
    }

    void FindPlayerHealth()
    {
        foreach (var c in FindObjectsOfType<Character>())
        {
            if (c.CharacterType != Character.CharacterTypes.Player) continue;

            playerHealth = c.CharacterHealth != null ? c.CharacterHealth : c.GetComponentInChildren<Health>();
            if (playerHealth != null)
            {
                playerHealth.OnDeath += OnPlayerDeath;
                break;
            }
        }
    }

    void OnPlayerDeath()
    {
        StartCoroutine(ShowGameOver());
    }

    IEnumerator ShowGameOver()
    {
        yield return new WaitForSecondsRealtime(gameOverDelay);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnDeath -= OnPlayerDeath;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }
}