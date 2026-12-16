using System.Collections;
using UnityEngine;

// Mengatur satu sampah: animasi jatuh, health, pergantian sprite kerusakan,
// suara, dan efek partikel saat dipukul atau hancur.
public class Trash : MonoBehaviour
{
    // Jumlah sampah yang sedang ada di meja (dipakai untuk membatasi kapasitas meja)
    public static int Count;

    [Header("Suara")]
    public AudioClip hitSound;       // suara tiap pukulan (opsional)
    public AudioClip destroySound;   // suara saat sampah hancur

    [Header("Nilai & Health")]
    public int value = 1;            // uang yang didapat saat hancur
    public int maxHealth = 3;        // total "nyawa" sampah

    [Header("Sprite per tahap (utuh -> rusak -> hancur)")]
    public Sprite[] damageSprites;   // gambar yang berganti sesuai sisa health

    [Header("Efek")]
    public GameObject destroyEffect; // partikel saat hancur
    public GameObject hitEffect;     // partikel kecil tiap pukulan (opsional)

    [Header("Efek jatuh")]
    public float fallTime = 0.5f;    // lama animasi jatuh (detik)
    public float startScale = 1.6f;  // ukuran awal (besar = seolah dekat kamera)

    int health;                      // sisa health saat ini
    bool landed;                     // true setelah sampah mendarat di meja
    Vector3 baseScale;               // ukuran normal sampah
    SpriteRenderer sr;               // komponen penampil gambar
    Coroutine punchRoutine;          // menyimpan animasi "denyut" yang sedang berjalan

    void Awake()
    {
        Count++;                                  // tambah hitungan sampah di meja
        baseScale = transform.localScale;         // simpan ukuran asli
        sr = GetComponent<SpriteRenderer>();
        health = maxHealth;                       // mulai dengan health penuh
        UpdateSprite();                           // tampilkan gambar utuh
    }

    // Saat sampah dihapus, kurangi hitungan agar meja punya ruang lagi
    void OnDestroy() { Count--; }

    // Dipanggil oleh spawner untuk memulai animasi jatuh ke titik target di meja
    public void Drop(Vector3 target)
    {
        StartCoroutine(DropRoutine(target));
    }

    // Animasi jatuh: bergerak ke target sambil mengecil dan berputar
    IEnumerator DropRoutine(Vector3 target)
    {
        Vector3 start = transform.position;
        float spin = Random.Range(-180f, 180f);   // total putaran acak (derajat)
        float t = 0f;                             // progres animasi 0 sampai 1

        while (t < 1f)
        {
            t += Time.deltaTime / fallTime;
            float k = Mathf.Clamp01(t);

            // geser dari titik awal ke target
            transform.position = Vector3.Lerp(start, target, k);

            // mengecil dari startScale ke ukuran normal (k*k = melambat di akhir)
            transform.localScale = baseScale * Mathf.Lerp(startScale, 1f, k * k);

            // berputar sesuai progres
            transform.rotation = Quaternion.Euler(0f, 0f, spin * k);

            yield return null;                    // tunggu frame berikutnya
        }

        transform.localScale = baseScale;         // pastikan ukuran akhir pas
        landed = true;                            // sekarang sampah boleh dipukul
    }

    // Dipanggil Unity saat sampah diketuk/diklik
    void OnMouseDown()
    {
        if (Ilham_MenuManager.Paused) return;     // abaikan ketukan saat game dijeda
        if (!landed) return;                      // abaikan kalau masih jatuh
        TakeHit();
    }

    // Mengurangi health dan menangani akibatnya (hancur atau hanya rusak)
    void TakeHit()
    {
        // kurangi health sebesar damage dari GameManager (naik lewat upgrade)
        health -= GameManager.Instance.Damage;

        // ---- Kasus 1: health habis -> sampah hancur ----
        if (health <= 0)
        {
            if (destroyEffect != null)
            {
                // munculkan partikel pecahan di posisi sampah
                GameObject fx = Instantiate(destroyEffect, transform.position, Quaternion.identity);

                // arahkan partikel agar terbang ke tong sampah
                var fly = fx.GetComponent<Ilham_ParticleToTarget>();
                if (fly != null) fly.target = GameManager.Instance.trashBin;
            }

            Ilham_AudioManager.Sfx(destroySound);   // suara hancur
            GameManager.Instance.AddMoney(value);   // tambah uang
            Destroy(gameObject);                    // hapus sampah
            return;                                 // selesai, abaikan kode di bawah
        }

        // ---- Kasus 2: masih bertahan -> hanya rusak ----
        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);   // partikel kecil

        Ilham_AudioManager.Sfx(hitSound);           // suara pukulan
        UpdateSprite();                             // ganti gambar sesuai kerusakan

        // ulangi animasi denyut dari awal bila masih berjalan
        if (punchRoutine != null) StopCoroutine(punchRoutine);
        punchRoutine = StartCoroutine(Punch());
    }

    // Memilih gambar berdasarkan sisa health
    void UpdateSprite()
    {
        if (sr == null || damageSprites == null || damageSprites.Length == 0) return;

        // makin sedikit health, makin tinggi nomor tahap kerusakan
        int stage = (maxHealth - health) * damageSprites.Length / maxHealth;
        stage = Mathf.Clamp(stage, 0, damageSprites.Length - 1);   // jaga agar tidak keluar array

        sr.sprite = damageSprites[stage];
    }

    // Animasi singkat: sampah mengecil lalu kembali normal tiap dipukul
    IEnumerator Punch()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.1f;             // durasi 0,1 detik
            float k = Mathf.Clamp01(t);
            transform.localScale = baseScale * Mathf.Lerp(0.85f, 1f, k);
            yield return null;
        }
        transform.localScale = baseScale;           // pastikan kembali ke ukuran normal
        punchRoutine = null;                        // tandai animasi selesai
    }
}