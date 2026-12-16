using UnityEngine;
using MoreMountains.TopDownEngine;

public class Farhan_GreenZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Character character = other.GetComponentInParent<Character>();
        if (character == null || character.CharacterType != Character.CharacterTypes.Player) return;

        if (Farhan_GoalManager.Instance != null)
            Farhan_GoalManager.Instance.ReachZone();
    }
}