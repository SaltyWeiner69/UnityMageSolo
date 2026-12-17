using System;
using UnityEngine;

public class CoinWallet : MonoBehaviour
{
    [SerializeField] WaveManager _waveManager;
    [SerializeField] int _coinsPerWave = 1;
    public int Coins { get; private set; }
    public event Action<int> CoinsChanged;

    public void Add(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        Coins += amount;
        CoinsChanged?.Invoke(Coins);
        Debug.Log($"Coins: {Coins}"); // TEMPORARY
    }

    public bool TrySpend(int amount)
    {
        if (Coins < amount)
        {
            return false;
        }
        Coins -= amount;
        CoinsChanged?.Invoke(Coins);
        return true;
    }

    private void OnWaveCleared(int wave)
    {
        Add(_coinsPerWave);
    }

    private void OnEnable()
    {
        _waveManager.WaveCleared += OnWaveCleared;
    }

    private void OnDisable()
    {
        _waveManager.WaveCleared -= OnWaveCleared;
    }
}
