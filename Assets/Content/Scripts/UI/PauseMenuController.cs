using UnityEngine;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject _pauseMenuObject;

    private void Start()
    {
        _pauseMenuObject.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && !GameState.IsGameOver)
        {
            ToggleCanvas();
        }
    }

    public void ToggleCanvas()
    {
        _pauseMenuObject.SetActive(!_pauseMenuObject.activeSelf);

        Time.timeScale = _pauseMenuObject.activeSelf
            ? 0f
            : 1f;
    }
}
