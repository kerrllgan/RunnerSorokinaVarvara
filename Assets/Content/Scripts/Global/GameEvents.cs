using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<float> OnPlayerHealthChanged;
    public static event Action OnPlayerDied;

    public static void PlayerHealthChanged(float currentHealth)
    {
        OnPlayerHealthChanged?.Invoke(currentHealth);
    }

    public static void PlayerDied()
    {
        GameState.IsGameOver = true;
        Time.timeScale = 0f;
        OnPlayerDied?.Invoke();
    }
}
