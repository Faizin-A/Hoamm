using System.Collections;
using TMPro;
using UnityEngine;

public class Dito_OpeningTypewriter : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup openingPanel;
    [SerializeField] private TMP_Text openingText;

    [Header("Opening Messages")]
    [TextArea(2, 5)]
    [SerializeField] private string[] messages;

    [Header("Typing Settings")]
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private float delayBetweenMessages = 1.5f;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 2f;

    private void Start()
    {
        // Hentikan seluruh waktu gameplay selama opening
        Time.timeScale = 0f;

        openingPanel.alpha = 1f;
        openingPanel.interactable = true;
        openingPanel.blocksRaycasts = true;

        StartCoroutine(PlayOpening());
    }

    private IEnumerator PlayOpening()
    {
        foreach (string message in messages)
        {
            yield return StartCoroutine(TypeMessage(message));

            yield return new WaitForSecondsRealtime(delayBetweenMessages);
        }

        // Fade out panel hitam
        yield return StartCoroutine(FadeOut());

        openingPanel.gameObject.SetActive(false);

        openingPanel.interactable = false;
        openingPanel.blocksRaycasts = false;

        // Lanjutkan gameplay setelah opening selesai
        Time.timeScale = 1f;
    }

    private IEnumerator TypeMessage(string message)
    {
        openingText.text = "";

        foreach (char character in message)
        {
            openingText.text += character;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        float startAlpha = openingPanel.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            openingPanel.alpha = Mathf.Lerp(
                startAlpha,
                0f,
                elapsed / fadeDuration
            );

            yield return null;
        }

        openingPanel.alpha = 0f;
    }
}
