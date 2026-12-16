using UnityEngine;
using MoreMountains.TopDownEngine;

public class Farhan_SupplyPickup : MonoBehaviour
{
    public AudioClip pickupSound;   // opsional

    void OnTriggerEnter(Collider other)
    {
        Character character = other.GetComponentInParent<Character>();
        if (character == null || character.CharacterType != Character.CharacterTypes.Player) return;

        if (Farhan_GoalManager.Instance != null)
            Farhan_GoalManager.Instance.AddSupply();

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Destroy(gameObject);
    }
}