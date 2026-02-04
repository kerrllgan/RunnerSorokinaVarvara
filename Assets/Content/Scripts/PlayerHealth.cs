using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float _damagePerObstacle = 10f;

    private float _maxHealth = 100f;

    private float _currentHealth;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<Damageable>(out var damageable))
        {
            ChangeHealth(-damageable.DamageValue);
        }
        else if (other.gameObject.TryGetComponent<Healable>(out var healable))
        {
            ChangeHealth(healable.HealValue);
        }

        other.gameObject.GetComponent<Renderer>().enabled = false;
    }

    public void ChangeHealth(float value)
    {
        _currentHealth += value;

        GameEvents.PlayerHealthChanged(_currentHealth);

        if (_currentHealth <= 0f)
        {
            _currentHealth = 0f;
            GameEvents.PlayerDied();
        }
        else if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }
}
