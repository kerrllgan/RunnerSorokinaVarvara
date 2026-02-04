using System.Collections.Generic;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [SerializeField] private float _spawnInterval = 2f;
    [SerializeField] private int _gridStep = 3;

    [Tooltip("Chance in percent")]
    [Range(0, 100)]
    [SerializeField] private int _projectileSpawnChance = 60;

    [Tooltip("Chance in percent")]
    [Range(0, 100)]
    [SerializeField] private int _rewardSpawnChance = 10;

    [Header("Projectile Configs")]
    [SerializeField] private ProjectileConfig _obstacleConfig;
    [SerializeField] private ProjectileConfig _rewardConfig;

    private List<GameObject> _spawnedProjectiles = new List<GameObject>();

    private void OnEnable()
    {
        _spawnedProjectiles.Clear();
        CancelInvoke();
        InvokeRepeating(nameof(SpawnProjectileWave), 0f, _spawnInterval);
    }

    private void SpawnProjectileWave()
    {
        for (int i = -_gridStep; i <= _gridStep; i += _gridStep)
        {
            for (int j = -_gridStep; j <= _gridStep; j += _gridStep)
            {
                bool shouldSpawn = Random.Range(0, 100) < _projectileSpawnChance;
                if (!shouldSpawn) continue;

                bool isReward = Random.Range(0, 100) < _rewardSpawnChance;
                ProjectileConfig targetConfig = isReward ? _rewardConfig : _obstacleConfig;

                var spawnPosition = transform.position;
                spawnPosition += new Vector3(0, i, j);

                _spawnedProjectiles.Add(SpawnProjectile(targetConfig, spawnPosition));
            }
        }

        if (_spawnedProjectiles.Count == 9)
        {
            var randomProjectile = _spawnedProjectiles[Random.Range(0, _spawnedProjectiles.Count)];
            _spawnedProjectiles.Remove(randomProjectile);
            Destroy(randomProjectile);
        }

        _spawnedProjectiles.Clear();
    }

    private GameObject SpawnProjectile(ProjectileConfig config, Vector3 position)
    {
        // Создаем препятствие
        GameObject newProjectile = Instantiate(config.GetRandomPrefab(), position, transform.rotation);

        var projectile = newProjectile.GetComponent<Projectile>();
        if (projectile == null)
        {
            projectile = newProjectile.AddComponent<Projectile>();
        }
        projectile.Initialize(config);

        return newProjectile;
    }
}
