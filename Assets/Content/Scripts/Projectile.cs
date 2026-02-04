using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float _speed;
    private float _lifetime;
    private float _spawnTime;

    public void Initialize(ProjectileConfig config)
    {
        _speed = config.Speed;
        _lifetime = config.Lifetime;
        _spawnTime = Time.time;
    }

    void Update()
    {
        transform.position += transform.forward * _speed * Time.deltaTime;

        // Проверка времени жизни
        if (Time.time - _spawnTime >= _lifetime)
        {
            Destroy(gameObject);
        }
    }
}
