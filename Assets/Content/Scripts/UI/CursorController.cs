using UnityEngine;

public class CursorController : MonoBehaviour
{
    private void Start()
    {
        ToggleCursor();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && !GameState.IsGameOver)
        {
            ToggleCursor();
        }
        else if (GameState.IsGameOver)
        {
            ToggleCursor();
        }
    }

    public void ToggleCursor()
    {
        Cursor.lockState = Cursor.lockState == CursorLockMode.Locked
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = !Cursor.visible;
    }

}
