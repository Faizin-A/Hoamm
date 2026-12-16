using UnityEngine;

public class Ilham_AudioManager : MonoBehaviour
{
    public static Ilham_AudioManager Instance;

    [Range(0f, 1f)] public float masterVolume = 1f;
    public float pitchVariation = 0.08f;   // variasi nada supaya tidak monoton
    public int poolSize = 8;               // jumlah suara yang bisa bersamaan

    AudioSource[] pool;
    int next;

    void Awake()
    {
        Instance = this;
        pool = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
        }
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        AudioSource s = pool[next];
        next = (next + 1) % pool.Length;

        s.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        s.volume = volume * masterVolume;
        s.clip = clip;
        s.Play();
    }

    // pemanggilan singkat dari script lain
    public static void Sfx(AudioClip clip, float volume = 1f)
    {
        if (Instance != null) Instance.Play(clip, volume);
    }
}