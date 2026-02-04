using UnityEngine;

public class GuideSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [SerializeField] private float _spawnInterval = 2f;

    [Header("Guide Settings")]
    [SerializeField] private ProjectileConfig _guideConfig;

    private void Start()
    {
        InvokeRepeating("SpawnGuide", Time.time, _spawnInterval);
    }

    private void SpawnGuide()
    {
        // Создаем препятствие
        GameObject newGuide = Instantiate(_guideConfig.GetRandomPrefab(), transform.position, transform.rotation);

        var projectile = newGuide.GetComponent<Projectile>();
        if (projectile == null)
        {
            projectile = newGuide.AddComponent<Projectile>();
        }
        projectile.Initialize(_guideConfig);
    }
}
