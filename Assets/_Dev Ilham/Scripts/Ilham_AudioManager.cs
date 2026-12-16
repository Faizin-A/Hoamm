using UnityEngine;

// Memutar efek suara (SFX) untuk seluruh game.
// Memakai beberapa "speaker" (AudioSource) yang dipakai bergiliran,
// sehingga banyak suara bisa berbunyi bersamaan tanpa saling memotong.
public class Ilham_AudioManager : MonoBehaviour
{
    // Akses cepat dari script lain
    public static Ilham_AudioManager Instance;

    [Range(0f, 1f)] public float masterVolume = 1f;   // pengali volume untuk semua efek suara
    public float pitchVariation = 0.08f;              // variasi nada acak supaya suara tidak monoton
    public int poolSize = 8;                          // jumlah suara yang bisa berbunyi bersamaan

    AudioSource[] pool;   // kumpulan speaker yang dipakai bergiliran
    int next;             // nomor speaker yang akan dipakai berikutnya

    void Awake()
    {
        Instance = this;

        // buat sejumlah AudioSource di objek ini
        pool = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;    // jangan berbunyi sendiri saat game mulai
        }
    }

    // Memutar satu suara
    // clip   : file suara yang diputar
    // volume : pengali volume khusus untuk suara ini (1 = normal)
    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;                    // slot suara kosong, abaikan

        // ambil speaker berikutnya, lalu geser ke speaker selanjutnya (berputar)
        AudioSource s = pool[next];
        next = (next + 1) % pool.Length;

        s.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);   // nada acak sedikit
        s.volume = volume * masterVolume;            // terapkan volume
        s.clip = clip;
        s.Play();
    }

    // Pemanggilan singkat dari script lain: Ilham_AudioManager.Sfx(suara);
    // Aman dipanggil walau AudioManager belum ada di scene.
    public static void Sfx(AudioClip clip, float volume = 1f)
    {
        if (Instance != null) Instance.Play(clip, volume);
    }
}