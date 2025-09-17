using UnityEngine;
using System.Collections;

public class SoundAndParticles : MonoBehaviour
{
    [Header("Настройки")]
    public AudioSource audioSource;       // источник звука
    public ParticleSystem particleSystem; // система частиц
    public Transform[] points;            // массив точек для телепортации
    public float soundInterval = 10f;     // интервал между звуками
    public float particleDelay = 0.2f;    // задержка перед запуском частиц
    public float startInterval = 10f;
    private void Start()
    {
        StartCoroutine(PlayRoutine());
    }

    IEnumerator PlayRoutine()
    {
        while (true)
        {
            // Проигрываем звук
            audioSource.Play();

            // Ждём 0.2 секунды
            yield return new WaitForSeconds(particleDelay);

            // Выбираем случайную точку
            if (points.Length > 0)
            {
                Transform randomPoint = points[Random.Range(0, points.Length)];
                particleSystem.transform.position = randomPoint.position;
            }

            // Запускаем систему частиц
            particleSystem.Play();

            // Ждём до следующего запуска
            yield return new WaitForSeconds(startInterval + soundInterval - particleDelay);
        }
    }
}
