using TMPro;
using UnityEngine;

public class PlayerScoreUI : MonoBehaviour
{
    [SerializeField] private PlayerScore _playerScore;
    [SerializeField] private TextMeshProUGUI _scoreText;

    void Update()
    {
        _scoreText.text = $"Score: {_playerScore.Value:N0}";
    }
}
