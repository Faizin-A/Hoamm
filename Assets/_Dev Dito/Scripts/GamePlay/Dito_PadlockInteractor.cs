using UnityEngine;

public class Dito_PadlockInteractor : Dito_InteractableObject
{
    private const string PromptOpen = "[ LMB ] Buka Gembok";
    private const string PromptOpened = "Gembok sudah terbuka";
    private const string MsgNoPlayer = "Player Interactor belum diatur";
    private const string MsgNoKey = "Tidak memegang kunci";
    private const string MsgWrongKey = "Kunci tidak sesuai";

    [Header("Padlock Settings")]
    public Dito_KeyColor lockColor;

    [Tooltip("Jika aktif, kunci hilang setelah berhasil membuka gembok.")]
    public bool consumeKeyOnUnlock = true;

    [Header("Padlock Visual")]
    public GameObject lockedPadlock;
    public GameObject unlockedPadlock;

    [Header("References")]
    [Tooltip("Dicari otomatis jika dikosongkan.")]
    public Dito_PlayerInteractor playerInteractor;

    public Collider interactionCollider;

    private bool isUnlocked;

    void Awake()
    {
        interactionName = "Gembok " + lockColor;

        if (playerInteractor == null)
            playerInteractor = FindObjectOfType<Dito_PlayerInteractor>();

        if (interactionCollider == null)
            interactionCollider = GetComponent<Collider>();
    }

    void Start()
    {
        SetPadlockVisual(false);
    }

    // ==========================================
    // UI
    // ==========================================

    public override string GetInteractionPrompt()
    {
        if (isUnlocked)
            return PromptOpened;

        string error = ValidateKey(out _);

        return error ?? PromptOpen;
    }

    // ==========================================
    // INTERACTION
    // ==========================================

    public override void Interact()
    {
        if (isUnlocked)
            return;

        string error = ValidateKey(out Dito_KeyItem key);

        if (error != null)
        {
            Debug.Log("[PADLOCK] " + error);
            return;
        }

        Unlock();

        if (consumeKeyOnUnlock)
            playerInteractor.ConsumeHeldKey();

        // Beritahu GameManager bahwa gembok berhasil dibuka.
        if (Dito_GameManager.Instance != null)
        {
            Dito_GameManager.Instance.RegisterPadlockUnlocked(lockColor);
        }
        else
        {
            Debug.LogError(
                "[PADLOCK] GameManager tidak ditemukan!"
            );
        }

        base.Interact();
    }

    // ==========================================
    // VALIDATION
    // ==========================================

    private string ValidateKey(out Dito_KeyItem key)
    {
        key = null;

        if (playerInteractor == null)
            return MsgNoPlayer;

        key = playerInteractor.HeldKey;

        if (key == null)
            return MsgNoKey;

        if (key.keyColor != lockColor)
            return MsgWrongKey;

        return null;
    }

    // ==========================================
    // UNLOCK
    // ==========================================

    private void Unlock()
    {
        if (Dito_AudioManager.Instance != null)
        {
            Dito_AudioManager.Instance.PlayGrabKey();
        }

        isUnlocked = true;

        SetPadlockVisual(true);

        if (interactionCollider != null)
            interactionCollider.enabled = false;

        Debug.Log(
            "[PADLOCK] Gembok " +
            lockColor + " berhasil dibuka!"
        );
    }

    // ==========================================
    // VISUAL
    // ==========================================

    private void SetPadlockVisual(bool unlocked)
    {
        if (lockedPadlock != null)
            lockedPadlock.SetActive(!unlocked);

        if (unlockedPadlock != null)
            unlockedPadlock.SetActive(unlocked);
    }
}
