using UnityEngine;

public class Dito_AudioManager : MonoBehaviour
{
    public static Dito_AudioManager Instance { get; private set; }

    [Header("Enemy Audio")]
    public AudioClip enemyHearPlayerSFX;
    public AudioClip enemyCaptureSFX;

    [Header("Environment Audio")]
    public AudioClip openDoorSFX;
    public AudioClip closeDoorSFX;
    public AudioClip openCabinetSFX;
    public AudioClip closeCabinetSFX;

    [Header("Item Audio")]
    public AudioClip grabItemSFX;
    public AudioClip grabKeySFX;

    [Header("Chase Audio")]
    public AudioClip chaseSFX;

    [Header("Player Footstep Audio")]
    public AudioClip walkFootstepSFX;
    public AudioClip runFootstepSFX;
    private AudioSource footstepAudioSource;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;

    private AudioSource audioSource;
    private AudioSource chaseAudioSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = masterVolume;

        // AudioSource khusus untuk suara chase.
        chaseAudioSource = gameObject.AddComponent<AudioSource>();

        chaseAudioSource.playOnAwake = false;
        chaseAudioSource.loop = true;
        chaseAudioSource.spatialBlend = 0f;
        chaseAudioSource.volume = masterVolume;

        // AudioSource khusus untuk langkah kaki player.
        footstepAudioSource = gameObject.AddComponent<AudioSource>();

        footstepAudioSource.playOnAwake = false;
        footstepAudioSource.loop = false;
        footstepAudioSource.spatialBlend = 0f;
        footstepAudioSource.volume = masterVolume;
    }

    void Update()
    {
        audioSource.volume = masterVolume;
        chaseAudioSource.volume = masterVolume;
        footstepAudioSource.volume = masterVolume;
    }

    // ==========================================
    // ENEMY AUDIO
    // ==========================================

    public void PlayEnemyHearPlayer()
    {
        PlaySFX(enemyHearPlayerSFX, "Enemy Hear Player");
    }

    public void PlayEnemyCapture()
    {
        PlaySFX(enemyCaptureSFX, "Enemy Capture");
    }

    // ==========================================
    // CHASE AUDIO
    // ==========================================

    public void PlayChase()
    {
        if (chaseSFX == null)
        {
            Debug.LogWarning("[AudioManager] Audio Chase belum diisi!");
            return;
        }

        // Jangan memulai ulang suara jika sudah berjalan.
        if (chaseAudioSource.isPlaying)
            return;

        chaseAudioSource.clip = chaseSFX;
        chaseAudioSource.loop = true;
        chaseAudioSource.Play();
    }

    public void StopChase()
    {
        if (chaseAudioSource != null && chaseAudioSource.isPlaying)
        {
            chaseAudioSource.Stop();
            chaseAudioSource.clip = null;
        }
    }

    // ==========================================
    // ENVIRONMENT AUDIO
    // ==========================================

    public void PlayOpenDoor()
    {
        PlaySFX(openDoorSFX, "Open Door");
    }

    public void PlayCloseDoor()
    {
        PlaySFX(closeDoorSFX, "Close Door");
    }

    public void PlayOpenCabinet()
    {
        PlaySFX(openCabinetSFX, "Open Cabinet");
    }

    public void PlayCloseCabinet()
    {
        PlaySFX(closeCabinetSFX, "Close Cabinet");
    }

    // ==========================================
    // ITEM AUDIO
    // ==========================================

    public void PlayGrabItem()
    {
        PlaySFX(grabItemSFX, "Grab Item");
    }

    public void PlayGrabKey()
    {
        PlaySFX(grabKeySFX, "Grab Key");
    }

    // ==========================================
    // GENERAL SFX
    // ==========================================

    private void PlaySFX(AudioClip clip, string audioName)
    {
        if (clip == null)
        {
            Debug.LogWarning("[AudioManager] Audio " + audioName + " belum diisi!");
            return;
        }

        audioSource.PlayOneShot(clip, masterVolume);
    }

    void OnDisable()
    {
        if (chaseAudioSource != null)
            chaseAudioSource.Stop();
    }


    public void PlayWalkFootstep()
    {
        if (walkFootstepSFX == null)
            return;

        footstepAudioSource.Stop();
        footstepAudioSource.clip = walkFootstepSFX;
        footstepAudioSource.Play();
    }

    public void PlayRunFootstep()
    {
        if (runFootstepSFX == null)
            return;

        footstepAudioSource.Stop();
        footstepAudioSource.clip = runFootstepSFX;
        footstepAudioSource.Play();
    }

    public void StopFootsteps()
    {
        if (footstepAudioSource != null &&
            footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();
        }
    }

}
