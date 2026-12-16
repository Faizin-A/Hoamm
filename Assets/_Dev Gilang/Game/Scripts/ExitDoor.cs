using UnityEngine; // library dasar Unity (MonoBehaviour, GameObject, Time, Vector2, AudioSource, dll)

// ExitDoor = logika pintu keluar dan kondisi menang.
// Alur: pintu terkunci -> semua kunci terkumpul -> pintu terbuka -> pemain mendekat -> layar menang.
// Script ini dipasang di object ExitDoor di scene.
public class ExitDoor : MonoBehaviour
{
    // Variabel public otomatis muncul di Inspector, jadi bisa diisi dengan drag and drop tanpa mengubah kode.
    public KeyCounterUI counter;   // drag KeyCounterText. Dibaca untuk tahu apakah kunci sudah cukup
    public GameObject blocker;     // drag child Blocker. Collider penghalang yang menutup pintu
    public GameObject winPanel;    // drag WinPanel. Layar menang, nonaktif di awal
    public SpriteRenderer visual;  // drag SpriteRenderer dari Visual. Gambar pintu
    public Sprite openSprite;      // drag sprite pintu terbuka
    public AudioClip winSound;     // drag sound efek menang
    [Range(0f, 1f)] public float winVolume = 1f; // volume suara menang, tampil sebagai slider 0 sampai 1
    public float triggerDistance = 2.5f;         // jarak pemain ke pintu agar dianggap menang

    // Variabel private (tanpa public): penanda status, tidak muncul di Inspector.
    bool opened;        // true setelah pintu terbuka, supaya aksi buka pintu hanya jalan sekali
    bool won;           // true setelah menang, supaya layar menang dan suara tidak berulang
    GameObject player;  // disimpan setelah dicari sekali, supaya tidak mencari terus tiap frame

    // Update dipanggil otomatis oleh Unity setiap frame.
    void Update()
    {
        // Pengaman: kalau referensi penting belum diisi di Inspector, berhenti supaya tidak error.
        if (counter == null || visual == null) return;

        // Tahap 1: buka pintu. Jalan satu kali saja, saat kunci sudah cukup dan pintu belum terbuka.
        if (!opened && counter.AllKeysCollected)
        {
            opened = true;
            Debug.Log("ExitDoor: pintu terbuka");                // pesan di Console, berguna untuk debugging
            if (blocker != null) blocker.SetActive(false);       // matikan penghalang, jalan menjadi terbuka
            if (openSprite != null) visual.sprite = openSprite;  // ganti gambar menjadi pintu terbuka
            visual.color = Color.white;                          // pastikan warna gambar normal (putih = tidak diwarnai)
        }

        // Kalau pintu belum terbuka, atau sudah menang, tidak ada lagi yang perlu dicek.
        if (!opened || won) return;

        // Cari pemain lewat Tag "Player". Dicari sekali, hasilnya disimpan di variabel player.
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return; // pemain belum ada (di-spawn oleh LevelManager), coba lagi di frame berikutnya

        // Tahap 2: hitung jarak pemain ke pintu.
        // Dipakai pengecekan jarak, bukan trigger collider, karena trigger collider
        // tidak terpicu (terhalang collider tilemap). Ini solusi praktis hasil debugging.
        float d = Vector2.Distance(player.transform.position, visual.transform.position);
        if (d < triggerDistance)
        {
            won = true;                       // kunci status menang, supaya blok ini tidak jalan dua kali
            Debug.Log("ExitDoor: menang");
            // Putar suara di posisi kamera utama (kalau tidak ada kamera MainCamera, pakai posisi object ini).
            // PlayClipAtPoint tetap bunyi walau Time.timeScale = 0, dan tidak butuh komponen Audio Source.
            if (winSound != null)
                AudioSource.PlayClipAtPoint(winSound, Camera.main != null ? Camera.main.transform.position : transform.position, winVolume);
            if (winPanel != null) winPanel.SetActive(true); // tampilkan layar menang
            Time.timeScale = 0f;              // hentikan waktu game: musuh dan gerakan berhenti
        }
    }
}
