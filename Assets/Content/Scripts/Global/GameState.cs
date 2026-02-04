using UnityEngine;

public static class GameState
{
    private static bool _isGameOver = false;

    public static bool IsGameOver
    {
        get { return _isGameOver; }
        set { _isGameOver = value; }
    }
}
