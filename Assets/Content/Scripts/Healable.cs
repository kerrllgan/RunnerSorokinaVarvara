using UnityEngine;

public class Healable : MonoBehaviour
{
    [SerializeField] private int _healValue = 20;

    public int HealValue => _healValue;
}
