using System.Collections;
using UnityEngine;

public class Trash : MonoBehaviour
{
    public static int Count;

    public int value = 1;
    public float fallTime = 0.5f;
    public float startScale = 1.6f;

    bool landed;
    Vector3 baseScale;

    void Awake()
    {
        Count++;
        baseScale = transform.localScale;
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
        if (!landed) return;
        GameManager.Instance.AddMoney(value);
        Destroy(gameObject);
    }
}