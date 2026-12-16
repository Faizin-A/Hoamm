using UnityEngine;
using UnityEngine.SceneManagement;   // library untuk memuat scene

// WinScreen = isi tombol "Main Lagi" di layar menang.
public class WinScreen : MonoBehaviour
{
    // Dipanggil dari event tombol Main Lagi.
    public void Restart()
    {
        Time.timeScale = 1f;   // wajib: ExitDoor menghentikan waktu (timeScale = 0) saat menang, jadi harus dikembalikan
        // Muat ulang scene yang sedang aktif. Scene harus terdaftar di Build Settings.
        // Setelah dimuat ulang, menu awal (StartMenu) muncul lagi.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
