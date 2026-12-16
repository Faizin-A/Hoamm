using System.Collections;
using UnityEngine;

public class Trash : MonoBehaviour
{
    public static int Count;

    [Header("Suara")]
    public AudioClip hitSound;       // tiap pukulan, opsional
    public AudioClip destroySound;   // saat hancur

    [Header("Nilai & Health")]
    public int value = 1;
    public int maxHealth = 3;

    [Header("Sprite per tahap (utuh -> rusak -> hancur)")]
    public Sprite[] damageSprites;
    [Header("Efek")]
    public GameObject destroyEffect;   // partikel saat hancur
    public GameObject hitEffect;       // partikel kecil tiap pukulan (opsional)

    [Header("Efek jatuh")]
    public float fallTime = 0.5f;
    public float startScale = 1.6f;

    int health;
    bool landed;
    Vector3 baseScale;
    SpriteRenderer sr;
    Coroutine punchRoutine;

    void Awake()
    {
        Count++;
        baseScale = transform.localScale;
        sr = GetComponent<SpriteRenderer>();
        health = maxHealth;
        UpdateSprite();
    }

    void OnDestroy() { Count--; }

    public void Drop(Vector3 target)
    {
        StartCoroutine(DropRoutine(target));
    }

    IEnumerator DropRoutine(Vector3 target)
    {
        Vector3 start = transform.position;
        float spin = Random.Range(-180f, 180f);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / fallTime;
            float k = Mathf.Clamp01(t);
            transform.position = Vector3.Lerp(start, target, k);
            transform.localScale = baseScale * Mathf.Lerp(startScale, 1f, k * k);
            transform.rotation = Quaternion.Euler(0f, 0f, spin * k);
            yield return null;
        }

        transform.localScale = baseScale;
        landed = true;
    }

    void OnMouseDown()
    {
        if (Ilham_MenuManager.Paused) return;
        if (!landed) return;
        TakeHit();
    }

    void TakeHit()
{
    health -= GameManager.Instance.Damage;

    if (health <= 0)
{
    if (destroyEffect != null)
    {
        GameObject fx = Instantiate(destroyEffect, transform.position, Quaternion.identity);
        var fly = fx.GetComponent<Ilham_ParticleToTarget>();
        if (fly != null) fly.target = GameManager.Instance.trashBin;
    }

    Ilham_AudioManager.Sfx(destroySound);
    GameManager.Instance.AddMoney(value);
    Destroy(gameObject);
    return;
}

    if (hitEffect != null)
        Instantiate(hitEffect, transform.position, Quaternion.identity);

    Ilham_AudioManager.Sfx(hitSound);
    UpdateSprite();

    if (punchRoutine != null) StopCoroutine(punchRoutine);
    punchRoutine = StartCoroutine(Punch());
}
    void UpdateSprite()
    {
        if (sr == null || damageSprites == null || damageSprites.Length == 0) return;

        int stage = (maxHealth - health) * damageSprites.Length / maxHealth;
        stage = Mathf.Clamp(stage, 0, damageSprites.Length - 1);
        sr.sprite = damageSprites[stage];
    }

    IEnumerator Punch()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.1f;
            float k = Mathf.Clamp01(t);
            transform.localScale = baseScale * Mathf.Lerp(0.85f, 1f, k);
            yield return null;
        }
        transform.localScale = baseScale;
        punchRoutine = null;
    }
}