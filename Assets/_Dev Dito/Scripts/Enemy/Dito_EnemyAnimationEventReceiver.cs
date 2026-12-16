using UnityEngine;

public class Dito_EnemyAnimationEventReceiver : MonoBehaviour
{
    public Dito_EnemyAI enemyAI;

    public void AnimationAttackHit()
    {
        if (enemyAI != null)
        {
            enemyAI.AnimationAttackHit();
        }
        else
        {
            Debug.LogWarning("EnemyAI belum dihubungkan!");
        }
    }
}