using UnityEngine;
using Random = UnityEngine.Random;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private Health _playerHealth;
    [SerializeField] private float _spawnInterval = 2f;
    private float _spawnTimer;

    private void HandlePlayerDied()
    {
        enabled = false;
    }

    private void OnEnable()
    {
        _playerHealth.Died += HandlePlayerDied;
    }

    private void OnDisable()
    {
        _playerHealth.Died -= HandlePlayerDied;
    }

    public void SpawnEnemy()
    {
        int index = Random.Range(0, _spawnPoints.Length);
        Transform point = _spawnPoints[index];
        GameObject enemy = Instantiate(_enemyPrefab, point.position, point.rotation);
        enemy.GetComponent<EnemyChase>().SetTarget(_playerHealth.transform);
        enemy.GetComponent<EnemyAttack>().SetTarget(_playerHealth);
    }

    void Update()
    {
        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer <= 0)
        {
            SpawnEnemy();
            _spawnTimer = _spawnInterval;
        }
    }
}
