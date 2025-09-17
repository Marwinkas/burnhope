using UnityEngine;

public class ParticleCollisionSound : MonoBehaviour
{
    public AudioSource audioSource; // сюда в инспекторе подтягиваешь звук

    void OnParticleCollision(GameObject other)
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}
