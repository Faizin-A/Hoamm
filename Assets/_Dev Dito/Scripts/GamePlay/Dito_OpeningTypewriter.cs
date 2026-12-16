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

    private bool skipTyping;
    private bool nextMessage;
    private bool isTyping;

    private void Start()
    {
        Time.timeScale = 0f;

        openingPanel.alpha = 1f;
        openingPanel.interactable = true;
        openingPanel.blocksRaycasts = true;

        StartCoroutine(PlayOpening());
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Space))
            return;

        if (isTyping)
        {
            skipTyping = true;
        }
        else
        {
            nextMessage = true;
        }
    }

    private IEnumerator PlayOpening()
    {
        foreach (string message in messages)
        {
            skipTyping = false;
            nextMessage = false;

            yield return StartCoroutine(TypeMessage(message));

            // Tunggu SPACE untuk melanjutkan
            while (!nextMessage)
                yield return null;
        }

        yield return StartCoroutine(FadeOut());

        openingPanel.gameObject.SetActive(false);
        openingPanel.interactable = false;
        openingPanel.blocksRaycasts = false;

        Time.timeScale = 1f;
    }

    private IEnumerator TypeMessage(string message)
    {
        isTyping = true;
        openingText.text = "";

        foreach (char character in message)
        {
            if (skipTyping)
            {
                openingText.text = message;
                break;
            }

            openingText.text += character;

            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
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