using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class Ilham_ParticleToTarget : MonoBehaviour
{
    public Transform target;
    public float scatterTime = 0.25f;
    public float flySpeed = 4f;
    public float pull = 8f;
    public float killDistance = 0.08f;

    ParticleSystem ps;
    ParticleSystem.Particle[] particles;

    void Awake() { ps = GetComponent<ParticleSystem>(); }

    void LateUpdate()
    {
        if (target == null) return;

        int max = ps.main.maxParticles;
        if (particles == null || particles.Length < max)
            particles = new ParticleSystem.Particle[max];

        int count = ps.GetParticles(particles);

        for (int i = 0; i < count; i++)
        {
            float age = particles[i].startLifetime - particles[i].remainingLifetime;
            if (age < scatterTime) continue;

            Vector3 to = target.position - particles[i].position;
            to.z = 0f;

            if (to.magnitude < killDistance)
            {
                particles[i].remainingLifetime = 0f;
                continue;
            }

            particles[i].velocity = Vector3.Lerp(
                particles[i].velocity,
                to.normalized * flySpeed,
                Time.deltaTime * pull);
        }

        ps.SetParticles(particles, count);
    }
}