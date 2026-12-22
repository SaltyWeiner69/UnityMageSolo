using System;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class EnemySpawnEntry
{
    public GameObject Prefab;
    public int FirstWave = 1;
    public float Weight = 1f;
}

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemySpawnEntry[] _enemies;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private Health _playerHealth;

    private GameObject PickPrefab(int wave)
    {
        float totalWeight = 0f;
        foreach (EnemySpawnEntry entry in _enemies)
        {
            if (wave >= entry.FirstWave) totalWeight += entry.Weight;
        }
        float roll = Random.Range(0f, totalWeight);
        foreach (EnemySpawnEntry entry in _enemies)
        {
            if (wave < entry.FirstWave)
            {
                continue;
            }
            roll -= entry.Weight;
            if (roll <= 0f)
            {
                return entry.Prefab;
            }
        }
        return _enemies[0].Prefab;
    }

    public Health SpawnEnemy(int wave)
    {
        int index = Random.Range(0, _spawnPoints.Length);
        Transform point = _spawnPoints[index];
        GameObject enemy = Instantiate(PickPrefab(wave), point.position, point.rotation);
        enemy.GetComponent<EnemyChase>().SetTarget(_playerHealth.transform);
        if (enemy.TryGetComponent(out EnemyAttack attack))
        {
            attack.SetTarget(_playerHealth);
        }
        if (enemy.TryGetComponent(out EnemyShoot shoot))
        {
            shoot.SetTarget(_playerHealth);
        }
        return enemy.GetComponent<Health>();
    }
}
