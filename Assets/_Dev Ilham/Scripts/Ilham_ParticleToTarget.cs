using UnityEngine;

// Mengarahkan partikel pecahan agar terbang ke sebuah target (mulut tong sampah),
// lalu menghilangkannya saat sudah sampai.
// Dipasang di prefab efek yang sama dengan komponen Particle System.
[RequireComponent(typeof(ParticleSystem))]
public class Ilham_ParticleToTarget : MonoBehaviour
{
    public Transform target;            // titik tujuan partikel (diisi oleh script Trash saat efek dimunculkan)
    public float scatterTime = 0.25f;   // waktu memencar bebas dulu sebelum mulai tersedot (detik)
    public float flySpeed = 4f;         // kecepatan terbang menuju target
    public float pull = 8f;             // seberapa cepat arah gerak berbelok ke target
    public float killDistance = 0.08f;  // jarak ke target saat partikel dianggap sudah sampai

    ParticleSystem ps;                      // komponen Particle System pada objek ini
    ParticleSystem.Particle[] particles;    // wadah untuk menampung data semua partikel

    void Awake() { ps = GetComponent<ParticleSystem>(); }

    // LateUpdate berjalan setelah Particle System memperbarui partikelnya di frame ini,
    // sehingga kita bisa mengubah arah geraknya sebelum frame digambar
    void LateUpdate()
    {
        if (target == null) return;   // tanpa target, biarkan partikel bergerak biasa

        // siapkan wadah sebesar jumlah maksimal partikel (dibuat sekali saja)
        int max = ps.main.maxParticles;
        if (particles == null || particles.Length < max)
            particles = new ParticleSystem.Particle[max];

        // ambil semua partikel yang sedang hidup; count = jumlah yang diambil
        int count = ps.GetParticles(particles);

        for (int i = 0; i < count; i++)
        {
            // umur partikel = umur total dikurangi sisa umur
            float age = particles[i].startLifetime - particles[i].remainingLifetime;
            if (age < scatterTime) continue;    // masih fase memencar, jangan diarahkan dulu

            // arah dan jarak dari partikel ke target (sumbu Z diabaikan karena game 2D)
            Vector3 to = target.position - particles[i].position;
            to.z = 0f;

            // sudah cukup dekat -> matikan partikel (sisa umur 0 membuatnya hilang)
            if (to.magnitude < killDistance)
            {
                particles[i].remainingLifetime = 0f;
                continue;
            }

            // belokkan kecepatan secara halus menuju target
            particles[i].velocity = Vector3.Lerp(
                particles[i].velocity,
                to.normalized * flySpeed,
                Time.deltaTime * pull);
        }

        // kembalikan data partikel yang sudah diubah ke Particle System
        ps.SetParticles(particles, count);
    }
}