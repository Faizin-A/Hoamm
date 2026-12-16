using UnityEngine;
using UnityEngine.SceneManagement;

public class Farhan_PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public string menuScene = "MainMenu";

    private bool paused;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        paused = false;
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        // jangan bisa pause saat layar menang atau kalah sudah tampil
        var gm = Farhan_GoalManager.Instance;
        if (gm != null && gm.CurrentStage == Farhan_GoalManager.Stage.Done) return;

        if (paused) Resume();
        else Pause();
    }

    public void Pause()
    {
        paused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void Resume()
    {
        paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void Restart()
    {
        ResetState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        ResetState();
        SceneManager.LoadScene(menuScene);
    }

    void ResetState()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}