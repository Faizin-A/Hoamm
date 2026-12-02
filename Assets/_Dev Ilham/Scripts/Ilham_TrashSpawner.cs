using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;
    public SpriteRenderer table;
    public float interval = 1.5f;
    public float margin = 0.6f;
    public int maxTrash = 30;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 1f, interval);
    }

    void Spawn()
    {
        if (Trash.Count >= maxTrash) return;

        GameObject prefab = trashPrefabs[Random.Range(0, trashPrefabs.Length)];
        GameObject obj = Instantiate(prefab, transform.position, Quaternion.identity);

        Bounds b = table.bounds;
        Vector3 target = new Vector3(
            Random.Range(b.min.x + margin, b.max.x - margin),
            Random.Range(b.min.y + margin, b.max.y - margin),
            0f);

        obj.GetComponent<Trash>().Drop(target);
    }
}