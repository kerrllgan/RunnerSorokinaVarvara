using UnityEngine;

public class CarController : MonoBehaviour
{
    [SerializeField] private float _blockSize = 3f;

    [SerializeField] private float _smoothing = 5f;

    private Vector2Int _localPos;

    private Vector3 TargetPosition => new Vector3(transform.position.x, _localPos.y * _blockSize, -_localPos.x * _blockSize);

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) Move(Vector2Int.up);
        if (Input.GetKeyDown(KeyCode.A)) Move(Vector2Int.left);
        if (Input.GetKeyDown(KeyCode.S)) Move(Vector2Int.down);
        if (Input.GetKeyDown(KeyCode.D)) Move(Vector2Int.right);

        _localPos = new Vector2Int(
            Mathf.Clamp(_localPos.x, -1, 1),
            Mathf.Clamp(_localPos.y, -1, 1)
        );

        transform.position = Vector3.Lerp(transform.position, TargetPosition, _smoothing * Time.deltaTime);
    }

    private void Move(Vector2Int vector)
    {
        _localPos += vector;
    }
}
