using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);

        if (Time.timeScale == 0f) Time.timeScale = 1f;
        if (GameState.IsGameOver) GameState.IsGameOver = false;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
