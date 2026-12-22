using System;
using UnityEngine;
public enum WaveState { Break, Spawning, WaitingForClear, Stopped}

public class WaveManager : MonoBehaviour
{
    [SerializeField] EnemySpawner _spawner;
    [SerializeField] Health _playerHealth;
    [SerializeField] int _baseEnemies = 3;
    [SerializeField] int _enemiesPerWave = 2;
    [SerializeField] float _minSpawnGap = 0.5f;
    [SerializeField] float _breakDuration = 5f;
    [SerializeField] float _baseSpawnGap = 2f;
    [SerializeField] float _gapDecreasePerWave = 0.1f;

    private int _enemiesLeftToSpawn;
    private float _spawnTimer;

    public int CurrentWave { get; private set; }
    public WaveState State { get; private set; }
    public int EnemiesAlive { get; private set; }
    public float BreakTimeLeft { get; private set; }

    public event Action<int> WaveStarted;
    public event Action<int> WaveCleared;
    public event Action<WaveState> StateChanged;

    private void StartBreak()
    {
        BreakTimeLeft = _breakDuration;
        SetState(WaveState.Break);
    }
    private void StartWave()
    {
        CurrentWave++;
        _enemiesLeftToSpawn = GetEnemyCount(CurrentWave);
        _spawnTimer = 0f;
        SetState(WaveState.Spawning);
        WaveStarted?.Invoke(CurrentWave);
    }
    private int GetEnemyCount(int wave) => _baseEnemies + _enemiesPerWave * (wave - 1);
    private float GetSpawnGap(int wave) => Mathf.Max(_minSpawnGap, _baseSpawnGap - _gapDecreasePerWave * (wave - 1));
    private void SetState(WaveState newState)
    {
        State = newState;
        StateChanged?.Invoke(newState);
    }
    private void ClearWave()
    {
        WaveCleared?.Invoke(CurrentWave);
        StartBreak();
    }
    private void OnEnemyDied()
    {
        EnemiesAlive--;
        if (State == WaveState.WaitingForClear && EnemiesAlive == 0)
        {
            ClearWave();
        }
    }
    private void SpawnOne()
    {
        Health enemyHealth = _spawner.SpawnEnemy(CurrentWave);
        enemyHealth.Died += OnEnemyDied;
        _enemiesLeftToSpawn--;
        EnemiesAlive++;
    }

    private void OnPlayerDied()
    {
        SetState(WaveState.Stopped);
    }
    private void OnEnable()
    {
        _playerHealth.Died += OnPlayerDied;
    }
    private void OnDisable()
    {
        _playerHealth.Died -= OnPlayerDied;
    }
    private void Start()
    {
        StartBreak();
    }

    private void Update()
    {
        switch (State)
        {
            case WaveState.Break:
                BreakTimeLeft -= Time.deltaTime;
                if (BreakTimeLeft <= 0f)
                {
                    StartWave();
                }
                break;

            case WaveState.Spawning:
                _spawnTimer -= Time.deltaTime;
                if (_spawnTimer <= 0f)
                {
                    SpawnOne();
                    _spawnTimer = GetSpawnGap(CurrentWave);
                    if (_enemiesLeftToSpawn == 0)
                    {
                        SetState(WaveState.WaitingForClear);
                    }
                }
                break;
        }
    }
}
