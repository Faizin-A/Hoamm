using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;
    public SpriteRenderer table;
    public Transform spawnPoint;
    public AudioClip fullSound;   // suara saat meja penuh (opsional)
    public AudioClip pressSound;

    [Header("Area mendarat (dihitung dari titik tengah Table)")]
    public Vector2 areaOffset = new Vector2(0f, 0.1f);
    public Vector2 areaSize = new Vector2(2.4f, 1.0f);

    public int maxTrash = 30;
    public float cooldown = 0.15f;

    float nextTime;

    void OnMouseDown()
{
    if (Ilham_MenuManager.Paused) return;
    if (Time.time < nextTime) return;
    nextTime = Time.time + cooldown;

    if (Trash.Count >= GameManager.Instance.MaxTrash)
    {
        // meja penuh: pakai suara khusus, atau suara tekan kalau slotnya kosong
        Ilham_AudioManager.Sfx(fullSound != null ? fullSound : pressSound);
        return;
    }

    Ilham_AudioManager.Sfx(pressSound);
    Spawn();
}

    void Spawn()
    {
        int index = GameManager.Instance.PickTrashIndex(trashPrefabs.Length);
        GameObject prefab = trashPrefabs[index];
        GameObject obj = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        obj.GetComponent<Trash>().Drop(RandomLandingPoint());
    }

    Vector3 RandomLandingPoint()
    {
        Vector2 c = (Vector2)table.transform.position + areaOffset;
        return new Vector3(
            Random.Range(c.x - areaSize.x / 2f, c.x + areaSize.x / 2f),
            Random.Range(c.y - areaSize.y / 2f, c.y + areaSize.y / 2f),
            0f);
    }

    // kotak kuning = area mendarat sampah
    void OnDrawGizmosSelected()
    {
        if (table == null) return;
        Vector2 c = (Vector2)table.transform.position + areaOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(c, new Vector3(areaSize.x, areaSize.y, 0f));
    }
}