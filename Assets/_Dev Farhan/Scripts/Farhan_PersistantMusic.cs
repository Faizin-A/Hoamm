using UnityEngine;

public class Farhan_PersistentMusic : MonoBehaviour
{
    private static Farhan_PersistentMusic instance;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}