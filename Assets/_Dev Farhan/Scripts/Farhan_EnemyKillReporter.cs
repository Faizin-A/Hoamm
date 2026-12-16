using UnityEngine;
using MoreMountains.TopDownEngine;

public class Farhan_EnemyKillReporter : MonoBehaviour
{
    public bool countsForMission = true;

    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        if (health != null) health.OnDeath += Report;
    }

    void OnDisable()
    {
        if (health != null) health.OnDeath -= Report;
    }

    void Report()
    {
        if (!countsForMission) return;
        if (Farhan_GoalManager.Instance != null)
            Farhan_GoalManager.Instance.AddKill(gameObject);
    }
}