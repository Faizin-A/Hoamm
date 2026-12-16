using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Ilham_MusicPlayer : MonoBehaviour
{
    public static Ilham_MusicPlayer Instance;

    public AudioClip music;
    [Range(0f, 1f)] public float volume = 0.35f;

    AudioSource src;

    void Awake()
    {
        Instance = this;
        src = GetComponent<AudioSource>();
        src.clip = music;
        src.loop = true;
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        src.volume = volume;
    }
    void Update()
{
    if (src != null) src.volume = volume;
}

    void Start()
    {
        if (music != null) src.Play();
    }

    // untuk tombol mute (opsional)
    public void ToggleMute()
    {
        src.mute = !src.mute;
    }
}