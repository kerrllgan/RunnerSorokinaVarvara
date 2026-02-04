using System.Collections.Generic;
using UnityEngine;

public class CityLooper : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject _cityPrefab;          // префаб квартала (asset, активный!)

    [Header("—тарт")]
    [SerializeField] private Vector3 _startPosition = Vector3.zero; // откуда выкладывать первую цепочку
    [SerializeField] private Vector3 _fixedRotationEuler = new Vector3(0f, -90f, 0f); // если улица смотрит в -90 по Y

    [Header("√еометри€ ленты")]
    [SerializeField] private float _blockLength = 200f;       // ƒЋ»Ќј одного сегмента вдоль улицы
    [SerializeField] private int _blocksAhead = 5;            // сколько держим ¬ѕ≈–≈ƒ» от старта (4Ц5 как ты просила)
    [SerializeField] private int _blocksBehind = 1;           // можно 0Ц1 позади (чтоб не под глазами исчезал)

    [Header("ƒвижение")]
    [SerializeField] private float _moveSpeed = 15f;          // скорость Ђгородаї на камеру
    [SerializeField] private Vector3 _worldDirection = Vector3.forward; // вдоль какой оси выстраивать (обычно +Z)

    private readonly List<GameObject> _ring = new List<GameObject>();
    private Vector3 _dir;
    private Quaternion _rot;

    private void Start()
    {
        if (!_cityPrefab)
        {
            Debug.LogError("[CityLooper] Ќе назначен cityPrefab");
            enabled = false;
            return;
        }

        _dir = _worldDirection;
        _dir.y = 0f;
        _dir = _dir.sqrMagnitude < 1e-6f
            ? Vector3.forward
            : _dir.normalized;
        _rot = Quaternion.Euler(_fixedRotationEuler);

        _ring.Clear();

        // выкладываем от -behind до +ahead относительно startPosition
        int total = Mathf.Max(1, _blocksBehind + _blocksAhead + 1);
        int startIdx = -_blocksBehind;

        for (int i = 0; i < total; i++)
        {
            int idx = startIdx + i;
            Vector3 pos = _startPosition + _dir * (idx * _blockLength);
            var b = Instantiate(_cityPrefab, pos, _rot);
            b.SetActive(true);
            _ring.Add(b);
        }
    }

    private void Update()
    {
        if (_ring.Count == 0) return;

        // равномерно едем на камеру
        Vector3 step = -_dir * _moveSpeed * Time.deltaTime;
        for (int i = 0; i < _ring.Count; i++)
            _ring[i].transform.position += step;

        // задн€€ граница: startPosition - blocksBehind * blockLength
        float backLimit = -_blocksBehind * _blockLength;

        // пока первый блок ушЄл дальше "хвостовой" границы Ч переносим за последний
        while (_ring.Count > 0 && SignedAlong(_ring[0].transform.position, _startPosition, _dir) < backLimit)
        {
            var first = _ring[0];
            var last = _ring[_ring.Count - 1];

            Vector3 newPos = last.transform.position + _dir * _blockLength;
            first.transform.SetPositionAndRotation(newPos, _rot);

            _ring.RemoveAt(0);
            _ring.Add(first);
        }
    }

    // проекци€ рассто€ни€ от A к B на dir (со знаком)
    private float SignedAlong(Vector3 a, Vector3 b, Vector3 alongDir)
        => Vector3.Dot(a - b, alongDir);
}
