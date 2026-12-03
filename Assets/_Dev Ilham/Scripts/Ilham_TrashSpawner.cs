using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;
    public SpriteRenderer table;
    public Transform spawnPoint;

    [Header("Area mendarat (dihitung dari titik tengah Table)")]
    public Vector2 areaOffset = new Vector2(0f, 0.1f);
    public Vector2 areaSize = new Vector2(2.4f, 1.0f);

    public int maxTrash = 30;
    public float cooldown = 0.15f;

    float nextTime;

    void OnMouseDown()
    {
        if (Time.time < nextTime) return;
        if (Trash.Count >= maxTrash) return;
        nextTime = Time.time + cooldown;

        Spawn();
    }

    void Spawn()
    {
        int count = Mathf.Min(GameManager.Instance.UnlockedTypes, trashPrefabs.Length);
        GameObject prefab = trashPrefabs[Random.Range(0, count)];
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