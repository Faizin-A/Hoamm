using System.Collections;
using UnityEngine;

// Efek visual vending machine saat diketuk: menyempit sebentar lalu kembali normal,
// disertai getaran kecil yang mereda. Hanya tampilan, tidak memengaruhi gameplay.
public class VendingPress : MonoBehaviour
{
    public float pressScale = 0.9f;   // ukuran saat paling "tertekan" (0,9 = 90% dari ukuran asli)
    public float duration = 0.15f;    // lama efek (detik)
    public float shake = 0.05f;       // kekuatan getaran (0 = tanpa getaran)

    Vector3 baseScale;     // ukuran asli vending machine
    Vector3 basePos;       // posisi asli vending machine
    Coroutine routine;     // menyimpan animasi yang sedang berjalan

    void Awake()
    {
        // simpan ukuran dan posisi asli untuk dikembalikan setelah efek selesai
        baseScale = transform.localScale;
        basePos = transform.position;
    }

    // Dipanggil Unity saat vending machine diketuk
    void OnMouseDown()
    {
        if (Ilham_MenuManager.Paused) return;    // tidak ada efek saat game dijeda

        // jika efek sebelumnya masih berjalan, hentikan dan kembalikan ke kondisi asli
        if (routine != null)
        {
            StopCoroutine(routine);
            transform.localScale = baseScale;
            transform.position = basePos;
        }

        routine = StartCoroutine(Press());       // mulai efek tekan
    }

    // Animasi tekan: menyempit lalu kembali ke ukuran asli sambil bergetar
    IEnumerator Press()
    {
        float t = 0f;    // progres animasi 0 sampai 1

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float k = Mathf.Clamp01(t);

            // ukuran bergerak dari pressScale kembali ke 1 (ukuran asli); kurva sin membuat awalnya cepat
            float s = Mathf.Lerp(pressScale, 1f, Mathf.Sin(k * Mathf.PI * 0.5f));
            transform.localScale = baseScale * s;

            // getaran kecil ke arah acak yang makin mereda seiring waktu (1 - k)
            Vector2 offset = Random.insideUnitCircle * shake * (1f - k);
            transform.position = basePos + (Vector3)offset;

            yield return null;    // tunggu frame berikutnya
        }

        // pastikan kembali persis ke ukuran dan posisi asli
        transform.localScale = baseScale;
        transform.position = basePos;
        routine = null;           // tandai animasi selesai
    }
}