using UnityEngine;

public class Ilham_MenuManager : MonoBehaviour
{
    public static Ilham_MenuManager Instance;
    public static bool Paused;          // dibaca script tap supaya tidak bisa ditap saat jeda

    public AudioClip victorySound;
    public GameObject pausePanel;
    public GameObject endingPanel;
    public GameObject thanksPanel;      // dipakai di build WebGL (opsional)

    void Awake()
    {
        Instance = this;
        Paused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (endingPanel != null) endingPanel.SetActive(false);
        if (thanksPanel != null) thanksPanel.SetActive(false);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Paused = false;
    }

  void SetPaused(bool value, bool pauseAudio = true)
{
    Paused = value;
    Time.timeScale = value ? 0f : 1f;
    AudioListener.pause = value && pauseAudio;
}

    // tombol Pause di pojok layar
    public void Pause()
    {
        if (Paused) return;
        SetPaused(true);
        pausePanel.SetActive(true);
    }

    // tombol "Lanjutkan"
    public void Resume()
    {
        pausePanel.SetActive(false);
        SetPaused(false);
    }

    // dipanggil GameManager saat semua upgrade selesai
    public void ShowEnding()
{
    SetPaused(true, false);                 // audio tidak dijeda supaya suara kemenangan terdengar
    Ilham_AudioManager.Sfx(victorySound);
    if (endingPanel != null) endingPanel.SetActive(true);
}

    // tombol "Tetap Main"
    public void ContinuePlaying()
    {
        endingPanel.SetActive(false);
        SetPaused(false);
    }

    // tombol "Keluar"
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        // game web tidak bisa menutup tab sendiri, jadi tampilkan layar terima kasih
        pausePanel.SetActive(false);
        endingPanel.SetActive(false);
        if (thanksPanel != null) thanksPanel.SetActive(true);
#else
        Application.Quit();
#endif
    }
}