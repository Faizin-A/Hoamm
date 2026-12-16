using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LoadingScreen : MonoBehaviour
{
    [Header("Loading UI")]
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private TMP_Text percentageText;

    [Header("Loading Settings")]
    [SerializeField] private float minimumLoadingTime = 3f;
    [SerializeField] private float finishDelay = 0.5f;

    public static string TargetScene;

    private void Start()
    {
        Time.timeScale = 1f;

        loadingBarFill.fillAmount = 0f;
        percentageText.text = "0%";

        StartCoroutine(LoadTargetScene());
    }

    private IEnumerator LoadTargetScene()
    {
        if (string.IsNullOrEmpty(TargetScene))
        {
            Debug.LogError("Scene tujuan belum ditentukan!");
            yield break;
        }

        float elapsed = 0f;
        float visualProgress = 0f;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(TargetScene);

        operation.allowSceneActivation = false;

        while (true)
        {
            elapsed += Time.unscaledDeltaTime;

            // Progress loading sebenarnya dari Unity
            float actualProgress =
                Mathf.Clamp01(operation.progress / 0.9f);

            // Progress buatan berdasarkan durasi minimum
            float timedProgress =
                Mathf.Clamp01(elapsed / minimumLoadingTime) * 0.9f;

            // Mengambil progress terendah agar tidak meloncat
            float targetProgress =
                Mathf.Min(actualProgress, timedProgress);

            // Menghaluskan pergerakan progress bar
            visualProgress = Mathf.MoveTowards(
                visualProgress,
                targetProgress,
                Time.unscaledDeltaTime * 0.4f
            );

            loadingBarFill.fillAmount = visualProgress;

            percentageText.text =
                Mathf.FloorToInt(visualProgress * 100f) + "%";

            // Jika scene sudah siap dan durasi minimum terpenuhi
            if (operation.progress >= 0.9f &&
                elapsed >= minimumLoadingTime)
            {
                break;
            }

            yield return null;
        }

        // Selesaikan progress menuju 100%
        while (visualProgress < 1f)
        {
            visualProgress = Mathf.MoveTowards(
                visualProgress,
                1f,
                Time.unscaledDeltaTime * 0.5f
            );

            loadingBarFill.fillAmount = visualProgress;

            percentageText.text =
                Mathf.FloorToInt(visualProgress * 100f) + "%";

            yield return null;
        }

        percentageText.text = "100%";

        yield return new WaitForSecondsRealtime(finishDelay);

        operation.allowSceneActivation = true;
    }
}