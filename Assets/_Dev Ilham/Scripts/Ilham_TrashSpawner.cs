using UnityEngine;

// Dipasang di vending machine: saat diketuk, mengeluarkan satu sampah
// yang jatuh ke titik acak di dalam meja.
public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;   // daftar prefab sampah (0 = Kaleng, 1 = Bottle, 2 = Glass Bottle)
    public SpriteRenderer table;        // gambar meja (dipakai sebagai acuan posisi area mendarat)
    public Transform spawnPoint;        // titik keluarnya sampah (di bawah vending machine)
    public AudioClip fullSound;         // suara saat meja penuh (opsional)
    public AudioClip pressSound;        // suara saat vending machine ditekan

    [Header("Area mendarat (dihitung dari titik tengah Table)")]
    public Vector2 areaOffset = new Vector2(0f, 0.1f);   // pergeseran kotak area dari titik tengah meja
    public Vector2 areaSize = new Vector2(2.4f, 1.0f);   // lebar dan tinggi kotak area mendarat

    public int maxTrash = 30;           // (tidak terpakai lagi, batasnya sekarang dari GameManager.MaxTrash)
    public float cooldown = 0.15f;      // jeda minimal antar ketukan (detik)

    float nextTime;                     // waktu paling cepat ketukan berikutnya diterima

    // Dipanggil Unity saat vending machine diketuk
    void OnMouseDown()
    {
        if (Ilham_MenuManager.Paused) return;     // abaikan ketukan saat game dijeda
        if (Time.time < nextTime) return;         // abaikan ketukan yang terlalu cepat
        nextTime = Time.time + cooldown;          // atur waktu ketukan berikutnya yang diterima

        // meja sudah penuh sesuai kapasitas (naik lewat upgrade)
        if (Trash.Count >= GameManager.Instance.MaxTrash)
        {
            // meja penuh: pakai suara khusus, atau suara tekan kalau slotnya kosong
            Ilham_AudioManager.Sfx(fullSound != null ? fullSound : pressSound);
            return;                               // tidak mengeluarkan sampah
        }

        Ilham_AudioManager.Sfx(pressSound);       // suara tekan
        Spawn();                                  // keluarkan sampah
    }

    // Memunculkan satu sampah dan menyuruhnya jatuh ke meja
    void Spawn()
    {
        // GameManager mengundi jenis sampah berdasarkan peluang upgrade
        int index = GameManager.Instance.PickTrashIndex(trashPrefabs.Length);
        GameObject prefab = trashPrefabs[index];

        // munculkan sampah di titik keluar
        GameObject obj = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        // mulai animasi jatuh ke titik acak di meja
        obj.GetComponent<Trash>().Drop(RandomLandingPoint());
    }

    // Mengembalikan titik acak di dalam kotak area mendarat
    Vector3 RandomLandingPoint()
    {
        // titik tengah kotak = posisi meja + pergeseran
        Vector2 c = (Vector2)table.transform.position + areaOffset;

        // pilih x dan y acak di dalam kotak
        return new Vector3(
            Random.Range(c.x - areaSize.x / 2f, c.x + areaSize.x / 2f),
            Random.Range(c.y - areaSize.y / 2f, c.y + areaSize.y / 2f),
            0f);
    }

    // Menggambar kotak kuning di Scene view saat objek dipilih (hanya untuk membantu mengatur area)
    void OnDrawGizmosSelected()
    {
        if (table == null) return;
        Vector2 c = (Vector2)table.transform.position + areaOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(c, new Vector3(areaSize.x, areaSize.y, 0f));
    }
}