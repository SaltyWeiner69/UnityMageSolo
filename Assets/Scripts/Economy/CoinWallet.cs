using System;
using UnityEngine;

public class CoinWallet : MonoBehaviour
{
    [SerializeField] WaveManager _waveManager;
    [SerializeField] int _coinsPerWave = 1;
    [SerializeField] int _wavesPerBonus = 3;
    public int Coins { get; private set; }
    public event Action<int> CoinsChanged;
    private void SaveCoins()
    {
        SaveData data = SaveSystem.Load();
        data.Coins = Coins;
        SaveSystem.Save(data);
    }

    public void Add(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        Coins += amount;
        CoinsChanged?.Invoke(Coins);
        SaveCoins();
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || Coins < amount)
        {
            return false;
        }
        Coins -= amount;
        CoinsChanged?.Invoke(Coins);
        SaveCoins();
        return true;
    }

    private void OnWaveCleared(int wave)
    {
        Add(_coinsPerWave + (wave - 1) / _wavesPerBonus);
    }

    private void Awake()
    {
        Coins = SaveSystem.Load().Coins;
    }

    private void OnEnable()
    {
        if (_waveManager != null)
        {
            _waveManager.WaveCleared += OnWaveCleared;
        }
    }

    private void OnDisable()
    {
        if (_waveManager != null)
        {
            _waveManager.WaveCleared -= OnWaveCleared;
        }
    }
}
