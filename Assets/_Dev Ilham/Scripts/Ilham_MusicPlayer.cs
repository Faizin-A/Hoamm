using UnityEngine;

// Memutar musik latar (backsound) yang berulang terus.
// Komponen AudioSource ditambahkan otomatis oleh Unity karena atribut di bawah.
[RequireComponent(typeof(AudioSource))]
public class Ilham_MusicPlayer : MonoBehaviour
{
    // Akses cepat dari script lain
    public static Ilham_MusicPlayer Instance;

    public AudioClip music;                          // lagu yang akan diputar
    [Range(0f, 1f)] public float volume = 0.35f;     // volume musik (0 = senyap, 1 = penuh)

    AudioSource src;                                 // pemutar suara yang dipakai musik

    void Awake()
    {
        Instance = this;
        src = GetComponent<AudioSource>();

        src.clip = music;            // pasang lagu
        src.loop = true;             // ulangi terus saat lagu selesai
        src.playOnAwake = false;     // jangan putar otomatis, dimulai manual di Start()
        src.spatialBlend = 0f;       // 0 = suara 2D (tidak terpengaruh posisi di scene)
        src.volume = volume;         // volume awal
    }

    // Dijalankan tiap frame: volume di Inspector langsung berlaku,
    // termasuk saat diubah ketika game sedang Play
    void Update()
    {
        if (src != null) src.volume = volume;
    }

    // Mulai memutar musik saat game dimulai
    void Start()
    {
        if (music != null) src.Play();
    }

    // Untuk tombol mute (opsional): bisukan atau nyalakan kembali musik
    public void ToggleMute()
    {
        src.mute = !src.mute;
    }
}