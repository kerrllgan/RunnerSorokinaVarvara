using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Slider _healthSlider;

    private void Awake()
    {
        _healthSlider.value = 1f;
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChanged += UpdateHealthSlider;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChanged -= UpdateHealthSlider;
    }

    private void UpdateHealthSlider(float currentHealth)
    {
        _healthSlider.value = currentHealth / 100f;
    }
}
