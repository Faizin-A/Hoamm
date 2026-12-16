using UnityEngine;

// Mengatur menu jeda (pause), layar ending, layar terima kasih, dan tombol keluar.
// Juga menyimpan status "dijeda" yang dibaca script lain.
public class Ilham_MenuManager : MonoBehaviour
{
    // Akses cepat dari script lain (misalnya GameManager memanggil ShowEnding)
    public static Ilham_MenuManager Instance;

    // true saat game dijeda; dibaca script tap supaya sampah dan vending machine tidak bisa diketuk
    public static bool Paused;

    public AudioClip victorySound;   // suara kemenangan saat ending
    public GameObject pausePanel;    // panel menu jeda
    public GameObject endingPanel;   // panel pop-up ending
    public GameObject thanksPanel;   // layar terima kasih (dipakai di build WebGL, opsional)

    void Awake()
    {
        Instance = this;

        // reset kondisi awal supaya game selalu mulai tidak dijeda
        Paused = false;
        Time.timeScale = 1f;            // waktu berjalan normal
        AudioListener.pause = false;    // suara tidak dijeda

        // semua panel disembunyikan saat game dimulai
        if (pausePanel != null) pausePanel.SetActive(false);
        if (endingPanel != null) endingPanel.SetActive(false);
        if (thanksPanel != null) thanksPanel.SetActive(false);
    }

    // Saat objek ini dihapus (misalnya pindah scene), kembalikan waktu dan suara ke normal
    void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Paused = false;
    }

    // Mengatur kondisi jeda
    // value      : true = jeda, false = lanjut
    // pauseAudio : true = suara ikut dijeda, false = suara tetap berbunyi (dipakai saat ending)
    void SetPaused(bool value, bool pauseAudio = true)
    {
        Paused = value;
        Time.timeScale = value ? 0f : 1f;                 // 0 = semua animasi berhenti
        AudioListener.pause = value && pauseAudio;        // jeda semua suara jika diminta
    }

    // Tombol Pause di pojok layar
    public void Pause()
    {
        if (Paused) return;              // abaikan jika sudah dijeda
        SetPaused(true);
        pausePanel.SetActive(true);      // tampilkan menu jeda
    }

    // Tombol "Lanjutkan"
    public void Resume()
    {
        pausePanel.SetActive(false);     // sembunyikan menu jeda
        SetPaused(false);                // game lanjut berjalan
    }

    // Dipanggil GameManager saat semua upgrade selesai
    public void ShowEnding()
    {
        SetPaused(true, false);                  // game berhenti, tetapi suara tidak dijeda agar kemenangan terdengar
        Ilham_AudioManager.Sfx(victorySound);    // mainkan suara kemenangan
        if (endingPanel != null) endingPanel.SetActive(true);
    }

    // Tombol "Tetap Main" di pop-up ending
    public void ContinuePlaying()
    {
        endingPanel.SetActive(false);
        SetPaused(false);                        // lanjut bermain seperti biasa
    }

    // Tombol "Keluar"
    public void QuitGame()
    {
#if UNITY_EDITOR
        // di editor: hentikan mode Play
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        // game web tidak bisa menutup tab sendiri, jadi tampilkan layar terima kasih
        pausePanel.SetActive(false);
        endingPanel.SetActive(false);
        if (thanksPanel != null) thanksPanel.SetActive(true);
#else
        // di build PC: tutup aplikasi
        Application.Quit();
#endif
    }
}