using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    [SerializeField] private float _scorePerSecond = 25f;

    private double _value;

    public double Value => _value;

    private void Update()
    {
        AccumulateScore();
    }

    private void AccumulateScore()
    {
        _value += _scorePerSecond * Time.deltaTime;
    }
}
