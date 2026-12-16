using System.Collections;
using UnityEngine;

public class VendingPress : MonoBehaviour
{
    public float pressScale = 0.9f;
    public float duration = 0.15f;
    public float shake = 0.05f;

    Vector3 baseScale;
    Vector3 basePos;
    Coroutine routine;

    void Awake()
    {
        baseScale = transform.localScale;
        basePos = transform.position;
    }

    void OnMouseDown()
    {
        if (Ilham_MenuManager.Paused) return;
        if (routine != null)
        {
            StopCoroutine(routine);
            transform.localScale = baseScale;
            transform.position = basePos;
        }
        routine = StartCoroutine(Press());
    }

    IEnumerator Press()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float k = Mathf.Clamp01(t);

            // menyempit cepat, lalu memantul kembali sedikit melewati ukuran asli
            float s = Mathf.Lerp(pressScale, 1f, Mathf.Sin(k * Mathf.PI * 0.5f));
            transform.localScale = baseScale * s;

            // getaran kecil yang mereda
            Vector2 offset = Random.insideUnitCircle * shake * (1f - k);
            transform.position = basePos + (Vector3)offset;

            yield return null;
        }

        transform.localScale = baseScale;
        transform.position = basePos;
        routine = null;
    }
}