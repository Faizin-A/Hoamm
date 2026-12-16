using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the gameplay pause panel and the player's gameplay input.
/// Assign the pause panel in the Inspector, then connect its buttons to
/// ResumeGame, MainMenu, or RestartGame.
/// </summary>
public class Dito_PauseManager : MonoBehaviour
{
    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    [Header("Gameplay Components")]
    [SerializeField] private Dito_FPSController playerController;
    [SerializeField] private Dito_PlayerInteractor playerInteractor;

    [Header("Audio")]
    [SerializeField] private bool pauseAudio = true;

    private bool isPaused;
    private float previousTimeScale = 1f;
    private bool previousAudioListenerPause;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (playerController == null)
        {
            playerController = FindObjectOfType<Dito_FPSController>();
        }

        if (playerInteractor == null)
        {
            playerInteractor = FindObjectOfType<Dito_PlayerInteractor>();
        }

        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(pauseKey))
            return;

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    /// <summary>Pauses gameplay and shows the assigned pause panel.</summary>
    public void PauseGame()
    {
        if (isPaused || !CanPause())
            return;

        previousTimeScale = Time.timeScale;
        previousAudioListenerPause = AudioListener.pause;
        isPaused = true;

        Time.timeScale = 0f;
        if (pauseAudio)
            AudioListener.pause = true;

        SetGameplayEnabled(false);
        if (pausePanel != null)
            pausePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>Closes the pause panel and resumes gameplay.</summary>
    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
        if (pauseAudio)
            AudioListener.pause = previousAudioListenerPause;

        SetGameplayEnabled(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>Can be assigned to a Resume button or used by another script.</summary>
    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    /// <summary>Can be assigned to a Main Menu button on the pause panel.</summary>
    public void MainMenu()
    {
        RestoreGameplayState();

        if (Dito_GameManager.Instance != null)
            Dito_GameManager.Instance.MainMenu();
        else
            SceneManager.LoadScene("MainMenuPMI");
    }

    /// <summary>Can be assigned to a Restart button on the pause panel.</summary>
    public void RestartGame()
    {
        RestoreGameplayState();

        if (Dito_GameManager.Instance != null)
            Dito_GameManager.Instance.RestartGame();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private bool CanPause()
    {
        // Do not open pause over the opening, caught, or game-clear sequences.
        if (Time.timeScale <= 0f)
            return false;

        Dito_GameManager gameManager = Dito_GameManager.Instance;
        return gameManager == null ||
               (!gameManager.IsPlayerCaught && !gameManager.IsGameClear);
    }

    private void SetGameplayEnabled(bool isEnabled)
    {
        if (playerController != null)
            playerController.enabled = isEnabled;

        if (playerInteractor != null)
            playerInteractor.enabled = isEnabled;
    }

    private void RestoreGameplayState()
    {
        if (!isPaused)
            return;

        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        if (pauseAudio)
            AudioListener.pause = previousAudioListenerPause;

        // Scene changes happen immediately after this; do not re-enable gameplay input.
    }
}
