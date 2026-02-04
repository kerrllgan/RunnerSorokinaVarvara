using UnityEngine;

public class DeathMenuController : MonoBehaviour
{
    [SerializeField] private GameObject _deathMenuObject;

    private void Start()
    {
        _deathMenuObject.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerDied += ShowDeathMenu;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDied -= ShowDeathMenu;
    }

    private void ShowDeathMenu()
    {
        _deathMenuObject.SetActive(true);
    }
}
