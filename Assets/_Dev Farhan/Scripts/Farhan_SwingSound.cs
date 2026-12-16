using UnityEngine;

public class Farhan_SwingSound : MonoBehaviour
{
    public Animator animator;          // Animator di Survivor_Character
    public AudioSource audioSource;
    public AudioClip swingClip;
    public string attackStateName = "melee_attack1";

    private int attackHash;
    private bool wasAttacking;

    void Awake()
    {
        attackHash = Animator.StringToHash(attackStateName);
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (animator == null) return;

        bool attacking = animator.GetCurrentAnimatorStateInfo(0).shortNameHash == attackHash;

        if (attacking && !wasAttacking && swingClip != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(swingClip);
        }
        wasAttacking = attacking;
    }
}