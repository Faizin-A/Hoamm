using UnityEngine;
using MoreMountains.TopDownEngine;   // library template (InputManager, WeaponAim)

// StartMenu = menahan game di menu awal sampai tombol Play ditekan.
// Selama menu tampil: waktu berhenti, input pemain mati, dan senjata tidak mengikuti mouse.
public class StartMenu : MonoBehaviour
{
    public GameObject menuPanel;   // drag StartSplash (panel menu awal)

    bool menuActive = true;        // true selama menu masih tampil
    GameObject reticle;            // titik bidik (crosshair), dicari saat runtime
    InputManager inputManager;     // pengelola input milik template

    // Start dipanggil sekali saat scene dimulai.
    void Start()
    {
        if (menuPanel != null) menuPanel.SetActive(true); // tampilkan menu
        Freeze();                                         // bekukan game
    }

    // Selama menu aktif, pembekuan diulang tiap frame. Alasannya pemain dan reticle
    // dibuat (spawn) oleh LevelManager setelah scene mulai, jadi baru ada setelah Start.
    void Update()
    {
        if (menuActive) Freeze();
    }

    // Membekukan game.
    void Freeze()
    {
        Time.timeScale = 0f;      // waktu berhenti
        Cursor.visible = true;    // kursor mouse ditampilkan supaya bisa klik tombol

        // Matikan input pemain, supaya tombol gerak dan serang tidak bekerja di balik menu.
        if (inputManager == null) inputManager = FindObjectOfType<InputManager>();
        if (inputManager != null) inputManager.InputDetectionActive = false;

        // Matikan semua WeaponAim. Pedang mengikuti mouse lewat Update, yang tetap jalan walau timeScale = 0.
        // Kelemahan yang diketahui: FindObjectsOfType dipanggil tiap frame selama menu tampil, jadi boros.
        // Perbaikannya: cari sekali saja di Start lalu simpan hasilnya.
        foreach (WeaponAim aim in FindObjectsOfType<WeaponAim>())
            aim.enabled = false;

        // Sembunyikan reticle. Dicari lewat nama karena dibuat saat runtime (ada akhiran "(Clone)").
        if (reticle == null) reticle = GameObject.Find("KoalaUIReticle(Clone)");
        if (reticle != null) reticle.SetActive(false);
    }

    // Dipanggil saat tombol Play ditekan. Dipasang di event Button Released pada MMTouchButton.
    public void OnPlayClicked()
    {
        menuActive = false;                                  // hentikan pembekuan berulang di Update
        if (menuPanel != null) menuPanel.SetActive(false);   // sembunyikan menu

        if (inputManager != null) inputManager.InputDetectionActive = true; // nyalakan lagi input pemain

        // Nyalakan lagi WeaponAim. Parameter true = ikut mencari object yang tidak aktif.
        foreach (WeaponAim aim in FindObjectsOfType<WeaponAim>(true))
            aim.enabled = true;

        if (reticle != null) reticle.SetActive(true);        // tampilkan lagi reticle

        Time.timeScale = 1f;                                 // waktu berjalan normal, game dimulai
    }
}
