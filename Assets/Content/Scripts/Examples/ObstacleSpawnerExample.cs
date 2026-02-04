using System.Collections.Generic;
using UnityEngine;

public class ObstacleWaveSpawnerExample : MonoBehaviour
{
    [Header("Anchors (перетащи сюда свои красные рамки)")]
    public List<Transform> anchors;

    [Header("Prefabs")]
    public List<GameObject> obstaclePrefabs;

    [Header("Timing")]
    public float spawnInterval = 2f;
    private float lastSpawnTime;

    [Header("Free windows (дыры дл€ манЄвра)")]
    [Range(1, 4)] public int minFreeSlots = 1;
    [Range(1, 4)] public int maxFreeSlots = 2;
    public bool contiguousGap = true;
    public int contiguousSize = 2;

    [Header("Player safety (опционально)")]
    public bool keepNearestToPlayerFree = false;
    public Transform player;

    [Header("Spawn placement (относительно рамки)")]
    public float offsetAlongCamera = -1f;     // смещение ¬ƒќЋ№ направлени€ камеры (от рамки к камере = отрицательное)
    public float offsetRight = 0f;            // поперЄк (вправо относительно камеры)
    public float offsetUp = 0f;

    [Header("Movement")]
    public bool moveTowardCamera = true;      // ¬ Ћ: летим к камере
    public Transform cameraRef;               // перетащи Main Camera
    public Vector3 movementDirection = Vector3.back; // используетс€, если moveTowardCamera = false
    public float speed = 15f;
    public float lifetime = 15f;

    void Start()
    {
        lastSpawnTime = Time.time - spawnInterval;
        if (minFreeSlots > maxFreeSlots) (minFreeSlots, maxFreeSlots) = (maxFreeSlots, minFreeSlots);
    }

    void Update()
    {
        if (Time.time - lastSpawnTime >= spawnInterval)
        {
            SpawnWave();
            lastSpawnTime = Time.time;
        }
    }

    void SpawnWave()
    {
        int n = anchors != null ? anchors.Count : 0;
        if (n == 0 || obstaclePrefabs == null || obstaclePrefabs.Count == 0) return;

        bool[] spawnHere = new bool[n];
        for (int i = 0; i < n; i++) spawnHere[i] = true;

        // резервируем дорожку игрока (если надо)
        int reservedIdx = -1;
        if (keepNearestToPlayerFree && player)
        {
            float best = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                float d = (anchors[i].position - player.position).sqrMagnitude;
                if (d < best) { best = d; reservedIdx = i; }
            }
            if (reservedIdx >= 0) spawnHere[reservedIdx] = false;
        }

        // оставл€ем 1Ц2 дырки
        int freeNeed = Random.Range(minFreeSlots, maxFreeSlots + 1);
        if (reservedIdx >= 0) freeNeed = Mathf.Max(0, freeNeed - 1);

        if (contiguousGap && freeNeed > 0)
        {
            int size = Mathf.Clamp(contiguousSize, 1, Mathf.Min(freeNeed, n));
            int start = Random.Range(0, n);
            for (int k = 0; k < size; k++)
                spawnHere[(start + k) % n] = false;
            freeNeed -= size;
        }
        while (freeNeed > 0)
        {
            int idx = Random.Range(0, n);
            if (spawnHere[idx]) { spawnHere[idx] = false; freeNeed--; }
        }

        // векторные базисы камеры (дл€ смещений/направлени€)
        Transform cam = cameraRef ? cameraRef : Camera.main?.transform;
        Vector3 camFwdXZ = Vector3.forward, camRightXZ = Vector3.right, camUp = Vector3.up;
        if (cam)
        {
            camFwdXZ = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            camRightXZ = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            camUp = Vector3.up;
        }

        // спавним
        for (int i = 0; i < n; i++)
        {
            if (!spawnHere[i]) continue;

            Transform a = anchors[i];

            // позици€: от рамки смещаемс€ вдоль камеры (обычно -1 к камере) + поперечные поправки
            Vector3 pos = a.position
                        + camFwdXZ * offsetAlongCamera
                        + camRightXZ * offsetRight
                        + camUp * offsetUp;

            GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Count)];
            GameObject go = Instantiate(prefab, pos, a.rotation);

            // направление движени€
            Vector3 dir = moveTowardCamera && cam ? (-camFwdXZ) : movementDirection.normalized;

            var mover = go.GetComponent<Projectile>();
            if (mover == null) mover = go.AddComponent<Projectile>();
            //mover.Initialize(dir, speed, lifetime);
        }
    }
}
