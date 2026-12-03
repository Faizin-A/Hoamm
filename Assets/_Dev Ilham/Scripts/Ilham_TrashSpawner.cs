using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;
    public SpriteRenderer table;
    public Transform spawnPoint;
    public float margin = 0.6f;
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
        GameObject prefab = trashPrefabs[Random.Range(0, trashPrefabs.Length)];
        GameObject obj = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        Bounds b = table.bounds;
        Vector3 target = new Vector3(
            Random.Range(b.min.x + margin, b.max.x - margin),
            Random.Range(b.min.y + margin, b.max.y - margin),
            0f);

        obj.GetComponent<Trash>().Drop(target);
    }
}