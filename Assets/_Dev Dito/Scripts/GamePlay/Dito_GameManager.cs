using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Dito_GameManager : MonoBehaviour
{
    public static Dito_GameManager Instance { get; private set; }

    [Header("Caught Panel")]
    public GameObject caughtPanel;
    public CanvasGroup caughtCanvasGroup;

    [Header("Game Clear Panel")]
    public GameObject gameClearPanel;
    public CanvasGroup gameClearCanvasGroup;

    [Header("Delay & Fade Settings")]
    [Min(0f)]
    public float showDelay = 2f;

    [Min(0f)]
    public float fadeDuration = 1.5f;

    [Header("Player References")]
    public Dito_FPSController playerController;
    public Dito_PlayerInteractor playerInteractor;

    private bool isPlayerCaught;
    private bool isGameClear;

    public bool IsPlayerCaught => isPlayerCaught;
    public bool IsGameClear => isGameClear;

    // Menyimpan warna gembok yang sudah berhasil dibuka.
    // Warna yang sama tidak akan dihitung dua kali.
    private HashSet<Dito_KeyColor> unlockedLockColors =
        new HashSet<Dito_KeyColor>();

    public int UnlockedLockCount => unlockedLockColors.Count;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;

        if (playerController == null)
            playerController = FindObjectOfType<Dito_FPSController>();

        if (playerInteractor == null)
            playerInteractor = FindObjectOfType<Dito_PlayerInteractor>();

        SetupPanel(caughtPanel, ref caughtCanvasGroup);
        SetupPanel(gameClearPanel, ref gameClearCanvasGroup);

        if (GetComponent<Dito_PauseManager>() == null)
            gameObject.AddComponent<Dito_PauseManager>();
    }

    void SetupPanel(GameObject panel, ref CanvasGroup canvasGroup)
    {
        if (panel == null)
            return;

        if (canvasGroup == null)
            canvasGroup = panel.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = panel.AddComponent<CanvasGroup>();

        panel.SetActive(false);

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    // ==========================================
    // PADLOCK PROGRESS
    // ==========================================

    public void RegisterPadlockUnlocked(Dito_KeyColor color)
    {
        if (isPlayerCaught || isGameClear)
            return;

        // Tambahkan warna hanya jika belum pernah dibuka.
        bool added = unlockedLockColors.Add(color);

        if (!added)
        {
            Debug.Log("[GAME] Gembok warna " + color +
                      " sudah pernah dihitung.");
            return;
        }

        Debug.Log(
            "[GAME] Gembok berhasil dibuka: " +
            color + " (" + UnlockedLockCount + "/3)"
        );

        // Semua tiga warna sudah terbuka.
        if (UnlockedLockCount >= 3)
        {
            StartGameClear();
        }
    }

    // ==========================================
    // GAME CLEAR
    // ==========================================

    void StartGameClear()
    {
        if (isGameClear || isPlayerCaught)
            return;

        if (gameClearPanel == null ||
            gameClearCanvasGroup == null)
        {
            Debug.LogError(
                "[GameManager] Game Clear Panel atau CanvasGroup belum diatur!"
            );
            return;
        }

        isGameClear = true;

        Debug.Log("[GAME] ALL THREE PADLOCKS UNLOCKED!");
        Debug.Log("[GAME] GAME CLEAR!");

        // Tampilkan cursor.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Hentikan kontrol player.
        DisablePlayerControls();

        // Hentikan seluruh gameplay.
        Time.timeScale = 0f;

        StartCoroutine(ShowGameClearPanel());
    }

    IEnumerator ShowGameClearPanel()
    {
        yield return new WaitForSecondsRealtime(showDelay);

        gameClearPanel.SetActive(true);
        gameClearCanvasGroup.alpha = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = fadeDuration > 0f
                ? Mathf.Clamp01(elapsedTime / fadeDuration)
                : 1f;

            gameClearCanvasGroup.alpha =
                Mathf.SmoothStep(0f, 1f, progress);

            yield return null;
        }

        gameClearCanvasGroup.alpha = 1f;
        gameClearCanvasGroup.interactable = true;
        gameClearCanvasGroup.blocksRaycasts = true;

        Debug.Log("[GameManager] Panel GAME CLEAR ditampilkan!");
    }

    // ==========================================
    // PLAYER CONTROL
    // ==========================================

    void DisablePlayerControls()
    {
        if (playerController != null)
            playerController.enabled = false;

        if (playerInteractor != null)
            playerInteractor.enabled = false;
    }

    // ==========================================
    // PLAYER CAUGHT
    // ==========================================

    public void PlayerCaught()
    {
        if (isPlayerCaught || isGameClear)
            return;

        isPlayerCaught = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (caughtPanel == null || caughtCanvasGroup == null)
        {
            Debug.LogError(
                "[GameManager] Caught Panel belum diatur!"
            );
            return;
        }

        StartCoroutine(ShowCaughtPanel());
    }

    IEnumerator ShowCaughtPanel()
    {
        yield return new WaitForSecondsRealtime(showDelay);

        caughtPanel.SetActive(true);
        caughtCanvasGroup.alpha = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = fadeDuration > 0f
                ? Mathf.Clamp01(elapsedTime / fadeDuration)
                : 1f;

            caughtCanvasGroup.alpha =
                Mathf.SmoothStep(0f, 1f, progress);

            yield return null;
        }

        caughtCanvasGroup.alpha = 1f;
        caughtCanvasGroup.interactable = true;
        caughtCanvasGroup.blocksRaycasts = true;

        Debug.Log("[GameManager] Panel ketangkap ditampilkan!");
    }

    // ==========================================
    // BUTTON FUNCTIONS
    // ==========================================

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuPMI");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.buildIndex);
    }
}
