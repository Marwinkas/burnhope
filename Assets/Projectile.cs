using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 20f;
    public GameObject explosionEffect;
    public AudioClip explosionSound;

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // ??????? ?????
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        // ????????? ????
        if (explosionSound != null)
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);

        // ?????????? ??????
        Destroy(gameObject);
    }
}
