using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.TopDownEngine;

public class Farhan_ZombieHitFlash : MonoBehaviour
{
    public Color flashColor = Color.white;
    public float intensity = 3f;          // makin besar makin putih
    public int flashCount = 3;            // jumlah kedipan
    public float flashDuration = 0.06f;   // lama tiap kedipan

    private Health health;
    private List<Material> materials = new List<Material>();
    private Coroutine routine;

    void Awake()
    {
        health = GetComponent<Health>();

        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            foreach (var m in r.materials)
            {
                m.EnableKeyword("_EMISSION");
                materials.Add(m);
            }
        }
    }

    void OnEnable()
    {
        if (health != null) health.OnHit += PlayFlash;
    }

    void OnDisable()
    {
        if (health != null) health.OnHit -= PlayFlash;
    }

    void PlayFlash()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetEmission(flashColor * intensity);
            yield return new WaitForSeconds(flashDuration);
            SetEmission(Color.black);
            yield return new WaitForSeconds(flashDuration);
        }
    }

    void SetEmission(Color c)
    {
        foreach (var m in materials)
            if (m != null && m.HasProperty("_EmissionColor"))
                m.SetColor("_EmissionColor", c);
    }
}