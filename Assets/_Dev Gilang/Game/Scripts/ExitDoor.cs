using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public KeyCounterUI counter;   // drag KeyCounterText
    public GameObject blocker;     // drag child Blocker
    public GameObject winPanel;    // drag WinPanel
    public SpriteRenderer visual;  // drag SpriteRenderer dari Visual
    public Sprite openSprite;      // drag sprite pintu terbuka
    public AudioClip winSound;     // drag sound efek menang
    [Range(0f, 1f)] public float winVolume = 1f;
    public float triggerDistance = 2.5f;

    bool opened;
    bool won;
    GameObject player;

    void Update()
    {
        if (counter == null || visual == null) return;

        if (!opened && counter.AllKeysCollected)
        {
            opened = true;
            Debug.Log("ExitDoor: pintu terbuka");
            if (blocker != null) blocker.SetActive(false);
            if (openSprite != null) visual.sprite = openSprite;
            visual.color = Color.white;
        }

        if (!opened || won) return;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        float d = Vector2.Distance(player.transform.position, visual.transform.position);
        if (d < triggerDistance)
        {
            won = true;
            Debug.Log("ExitDoor: menang");
            if (winSound != null)
                AudioSource.PlayClipAtPoint(winSound, Camera.main != null ? Camera.main.transform.position : transform.position, winVolume);
            if (winPanel != null) winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}