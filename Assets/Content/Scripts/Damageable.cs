using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private int _damageValue = 10;

    public int DamageValue => _damageValue;
}
