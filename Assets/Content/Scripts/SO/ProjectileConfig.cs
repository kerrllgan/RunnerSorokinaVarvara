using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileConfig", menuName = "ScriptableObjects/ProjectileConfig")]
public class ProjectileConfig : ScriptableObject
{
    public GameObject[] PossiblePrefabs;
    public float Speed;
    public float Lifetime;

    public GameObject GetRandomPrefab()
    {
        return PossiblePrefabs.Length == 1
            ? PossiblePrefabs[0]
            : PossiblePrefabs[Random.Range(0, PossiblePrefabs.Length)];
    }
}
