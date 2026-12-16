using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Farhan_GoalManager : MonoBehaviour
{
    public static Farhan_GoalManager Instance;

    [Header("Misi")]
    public int suppliesNeeded = 3;
    public int enemiesNeeded = 3;
    public TMP_Text objectiveText;
    public GameObject greenZone;
    public bool hideZoneUntilReady = true;

    [Header("Layar Menang")]
    public GameObject finishPanel;
    public TMP_Text finishText;
    public float fadeDuration = 2.5f;
    public float textDelay = 0.5f;
    public float textFadeDuration = 1.5f;
    public float slowMotionScale = 0.3f;
    public string menuScene = "MainMenu";

    [Header("Suara Menang")]
    public AudioSource bgmSource;       // Audio Source di object BGM
    public AudioSource victorySource;   // Audio Source di GoalManager
    public AudioClip victoryClip;
    public float bgmFadeDuration = 1.5f;

    public enum Stage { Supplies, Enemies, Escape, Done }
    public Stage CurrentStage { get; private set; } = Stage.Supplies;

    int supplies;
    int kills;
    HashSet<int> killedIds = new HashSet<int>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (greenZone != null && hideZoneUntilReady) greenZone.SetActive(false);
        if (finishPanel != null) finishPanel.SetActive(false);
        Refresh();
    }

    public void AddSupply()
    {
        supplies++;
        Refresh();
    }

    public void AddKill(GameObject enemy)
    {
        if (enemy == null) return;
        if (!killedIds.Add(enemy.GetInstanceID())) return; // sudah pernah dihitung
        kills++;
        Refresh();
    }

    public void ReachZone()
    {
        if (CurrentStage == Stage.Done) return;

        if (CurrentStage != Stage.Escape)
        {
            ShowTemporary("Selesaikan misi dulu!");
            return;
        }

        CurrentStage = Stage.Done;
        CancelInvoke(nameof(Refresh));
        if (greenZone != null) greenZone.SetActive(false);
        if (objectiveText != null) objectiveText.text = "";
        StartCoroutine(FadeOutBGM());
        if (victorySource != null && victoryClip != null)
            victorySource.PlayOneShot(victoryClip);
        StartCoroutine(FinishSequence());
    }

        IEnumerator FinishSequence()
    {
        if (finishPanel == null) yield break;

        finishPanel.SetActive(true);

        CanvasGroup group = finishPanel.GetComponent<CanvasGroup>();
        if (group == null) group = finishPanel.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        SetTextAlpha(0f);

        // 1. layar perlahan menghitam, waktu melambat
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / fadeDuration);
            group.alpha = k;
            Time.timeScale = Mathf.Lerp(1f, slowMotionScale, k);
            yield return null;
        }
        group.alpha = 1f;

        // 2. jeda sebentar
        yield return new WaitForSecondsRealtime(textDelay);

        // 3. tulisan muncul perlahan
        t = 0f;
        while (t < textFadeDuration)
        {
            t += Time.unscaledDeltaTime;
            SetTextAlpha(Mathf.Clamp01(t / textFadeDuration));
            yield return null;
        }
        SetTextAlpha(1f);

        Time.timeScale = 0f;
    }
        void SetTextAlpha(float a)
    {
        if (finishText == null) return;
        Color c = finishText.color;
        c.a = a;
        finishText.color = c;
    }

    IEnumerator FadeOutBGM()
    {
        if (bgmSource == null) yield break;

        float startVolume = bgmSource.volume;
        float t = 0f;
        while (t < bgmFadeDuration)
        {
            t += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, t / bgmFadeDuration);
            yield return null;
        }
        bgmSource.Stop();
        bgmSource.volume = startVolume;
    }

    void ShowTemporary(string msg)
    {
        if (objectiveText == null) return;
        objectiveText.text = msg;
        CancelInvoke(nameof(Refresh));
        Invoke(nameof(Refresh), 2f);
    }

    void Refresh()
    {
        if (CurrentStage == Stage.Done) return;

        if (supplies < suppliesNeeded)
            CurrentStage = Stage.Supplies;
        else if (kills < enemiesNeeded)
            CurrentStage = Stage.Enemies;
        else
            CurrentStage = Stage.Escape;

        if (greenZone != null && hideZoneUntilReady)
            greenZone.SetActive(CurrentStage == Stage.Escape);

        if (objectiveText == null) return;

        switch (CurrentStage)
        {
            case Stage.Supplies:
                objectiveText.text = "Misi 1/3: Kumpulkan supplies (" + supplies + "/" + suppliesNeeded + ")";
                break;
            case Stage.Enemies:
                objectiveText.text = "Misi 2/3: Kalahkan zombie (" + kills + "/" + enemiesNeeded + ")";
                break;
            case Stage.Escape:
                objectiveText.text = "Misi 3/3: Lari ke zona hijau!";
                break;
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}