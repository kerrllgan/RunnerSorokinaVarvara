using UnityEngine;

public class SimpleRotation : MonoBehaviour
{
    // Скорость в градусах за секунду
    [SerializeField] private float _rotationSpeed;

    [Header("Rotation Axes")]
    [SerializeField] private bool _rotateX;
    [SerializeField] private bool _rotateY;
    [SerializeField] private bool _rotateZ;

    private void Update()
    {
        if (_rotateX)
        {
            transform.Rotate(Vector3.right * _rotationSpeed * Time.deltaTime);
        }

        if (_rotateY)
        {
            transform.Rotate(Vector3.up * _rotationSpeed * Time.deltaTime);
        }

        if (_rotateZ)
        {
            transform.Rotate(Vector3.forward * _rotationSpeed * Time.deltaTime);
        }
    }
}
