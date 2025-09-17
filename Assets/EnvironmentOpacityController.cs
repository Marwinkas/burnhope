using UnityEngine;

public class EnvironmentOpacityController : MonoBehaviour
{
    [Header("Ссылка на персонажа")]
    [SerializeField] private Transform character;

    [Header("Материал стен")]
    [SerializeField] private Material wallMaterial;

    [Header("Материал террейна")]
    [SerializeField] private Material terrainMaterial;

    [Header("Граница по высоте Y")]
    [SerializeField] private float heightThreshold = 1.0f;

    [Header("Время плавного перехода (сек)")]
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Плавной переход")]
    [SerializeField] private float Wallfade = 0.5f;

    private float wallAlphaTarget;
    private float wallAlphaCurrent;
    private float terrainAlphaTarget;
    private float terrainAlphaCurrent;

    void Start()
    {
        if (wallMaterial != null) wallAlphaCurrent = wallMaterial.color.a;
        if (terrainMaterial != null) terrainAlphaCurrent = terrainMaterial.color.a;
    }

    void Update()
    {
        if (character == null) return;

        float y = character.position.y;

        // Определяем целевые значения прозрачности
        wallAlphaTarget = (y > heightThreshold) ? 1f : Wallfade;
        terrainAlphaTarget = (y > heightThreshold) ? 1f : 0f;

        // Плавно меняем прозрачность стен
        if (wallMaterial != null)
        {
            wallAlphaCurrent = Mathf.Lerp(wallAlphaCurrent, wallAlphaTarget, Time.deltaTime / fadeDuration);
            Color c = wallMaterial.color;
            c.a = wallAlphaCurrent;
            wallMaterial.color = c;
        }

        // Плавно меняем прозрачность террейна
        if (terrainMaterial != null)
        {
            terrainAlphaCurrent = Mathf.Lerp(terrainAlphaCurrent, terrainAlphaTarget, Time.deltaTime / fadeDuration);
            Color c = terrainMaterial.color;
            c.a = terrainAlphaCurrent;
            terrainMaterial.color = c;
        }
    }
}