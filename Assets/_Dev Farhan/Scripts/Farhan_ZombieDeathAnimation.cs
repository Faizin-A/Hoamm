using UnityEngine;
using MoreMountains.TopDownEngine;

public class Farhan_ZombieDeathAnimation : MonoBehaviour
{
    public Animator animator;
    public AudioSource audioSource;
    public AudioClip deathClip;
    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        if (animator == null) animator = GetComponent<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        health.OnDeath += PlayDeath;
    }

    void OnDisable()
    {
        health.OnDeath -= PlayDeath;
    }

    void PlayDeath()
    {
        animator.SetBool("Walking", false);
        animator.SetBool("Dead", true);

        if (audioSource != null && deathClip != null)
            audioSource.PlayOneShot(deathClip);
    }
}