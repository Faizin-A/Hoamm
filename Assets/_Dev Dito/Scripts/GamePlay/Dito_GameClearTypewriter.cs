using System.Collections;
using TMPro;
using UnityEngine;

public class Dito_GameClearTypewriter : MonoBehaviour
{
    [Header("Text Reference")]
    public TMP_Text targetText;

    [Header("Messages")]
    [TextArea(2, 5)]
    public string[] messages;

    [Header("Typing Settings")]
    [Min(0f)]
    public float typingSpeed = 0.05f;

    [Min(0f)]
    public float delayBetweenMessages = 2f;

    [Header("Completion Settings")]
    public TMP_Text continuePrompt;

    public string continueMessage =
        "TEKAN SPACE UNTUK KEMBALI KE MENU";

    public bool playOnEnable = true;

    private Coroutine typingCoroutine;
    private bool isTypingComplete;
    private bool isLoadingMenu;

    private void OnEnable()
    {
        if (playOnEnable)
            PlaySequence();
    }

    private void OnDisable()
    {
        StopSequence();
    }

    private void Update()
    {
        // SPACE hanya dapat digunakan setelah semua teks selesai.
        if (!isTypingComplete || isLoadingMenu)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ReturnToMainMenu();
        }
    }

    // ==========================================
    // START SEQUENCE
    // ==========================================

    public void PlaySequence()
    {
        if (targetText == null)
        {
            Debug.LogError(
                "[GameClearTypewriter] Target Text belum diatur!"
            );
            return;
        }

        if (messages == null || messages.Length == 0)
        {
            Debug.LogWarning(
                "[GameClearTypewriter] Array Messages kosong!"
            );
            return;
        }

        StopSequence();

        isTypingComplete = false;
        isLoadingMenu = false;

        targetText.text = "";

        if (continuePrompt != null)
        {
            continuePrompt.text = "";
            continuePrompt.gameObject.SetActive(false);
        }

        typingCoroutine = StartCoroutine(TypeMessages());
    }

    // ==========================================
    // TYPEWRITER
    // ==========================================

    private IEnumerator TypeMessages()
    {
        for (int i = 0; i < messages.Length; i++)
        {
            string currentMessage = messages[i];

            targetText.text = "";

            for (int j = 0; j < currentMessage.Length; j++)
            {
                targetText.text += currentMessage[j];

                yield return new WaitForSecondsRealtime(
                    typingSpeed
                );
            }

            if (i < messages.Length - 1)
            {
                yield return new WaitForSecondsRealtime(
                    delayBetweenMessages
                );
            }
        }

        // Semua teks sudah selesai.
        isTypingComplete = true;
        typingCoroutine = null;

        ShowContinuePrompt();

        Debug.Log(
            "[GameClearTypewriter] Semua teks selesai. " +
            "Tekan SPACE untuk kembali ke menu."
        );
    }

    // ==========================================
    // CONTINUE PROMPT
    // ==========================================

    private void ShowContinuePrompt()
    {
        if (continuePrompt == null)
            return;

        continuePrompt.gameObject.SetActive(true);
        continuePrompt.text = continueMessage;
    }

    // ==========================================
    // RETURN TO MENU
    // ==========================================

    private void ReturnToMainMenu()
    {
        if (isLoadingMenu)
            return;

        isLoadingMenu = true;

        Debug.Log(
            "[GameClearTypewriter] Player menekan SPACE. " +
            "Kembali ke Main Menu."
        );

        if (Dito_GameManager.Instance != null)
        {
            Dito_GameManager.Instance.MainMenu();
        }
        else
        {
            Debug.LogError(
                "[GameClearTypewriter] Dito_GameManager tidak ditemukan!"
            );

            isLoadingMenu = false;
        }
    }

    // ==========================================
    // STOP / RESTART
    // ==========================================

    public void StopSequence()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
    }

    public void RestartSequence()
    {
        PlaySequence();
    }
}
