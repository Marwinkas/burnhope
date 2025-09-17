using UnityEngine;
using System.Collections;

public class TANK : MonoBehaviour
{
    public float speed = 5f;
    public ParticleSystem shootParticles;
    public ParticleSystem shootParticles2;
    public AudioSource shootAudio;

    private Rigidbody rb;
    private bool canShoot = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (shootParticles != null) shootParticles.Stop();
        if (shootParticles2 != null) shootParticles2.Stop();
        StartCoroutine(ShootingCycle());
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + transform.forward * speed * Time.fixedDeltaTime);
    }

    IEnumerator ShootingCycle()
    {
        while (true)
        {
            // Стрельба 5 секунд
            canShoot = true;
            if (shootParticles != null) shootParticles.Play();
            if (shootParticles != null) shootParticles2.Play();
            float shootTime = 4f;
            while (shootTime > 0f)
            {
                shootAudio.PlayOneShot(shootAudio.clip);
                yield return new WaitForSeconds(0.1f); // эффект каждые 0.1 сек
                shootTime -= 0.1f;
            }

            // Перезарядка 5 секунд
            canShoot = false;
            if (shootParticles != null) shootParticles.Stop();
            if (shootParticles != null) shootParticles2.Stop();
            yield return new WaitForSeconds(4f);
        }
    }
}
