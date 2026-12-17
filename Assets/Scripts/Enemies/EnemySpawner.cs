using UnityEngine;
using Random = UnityEngine.Random;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private Health _playerHealth;

    public Health SpawnEnemy()
    {
        int index = Random.Range(0, _spawnPoints.Length);
        Transform point = _spawnPoints[index];
        GameObject enemy = Instantiate(_enemyPrefab, point.position, point.rotation);
        enemy.GetComponent<EnemyChase>().SetTarget(_playerHealth.transform);
        enemy.GetComponent<EnemyAttack>().SetTarget(_playerHealth);
        return enemy.GetComponent<Health>();
    }
}
