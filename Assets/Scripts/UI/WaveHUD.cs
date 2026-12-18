using TMPro;
using UnityEngine;

public class WaveHUD : MonoBehaviour
{
    [SerializeField] WaveManager _waveManager;
    [SerializeField] CoinWallet _wallet;
    [SerializeField] TMP_Text _waveText;
    [SerializeField] TMP_Text _coinText;
    [SerializeField] TMP_Text _breakText;

    private void OnWaveStarted(int wave)
    {
        _waveText.text = $"Wave {wave}";
    }

    private void OnCoinsChanged(int coins)
    {
        _coinText.text = $"Coins {coins}";
    }

    private void OnStateChanged(WaveState state)
    {
        _breakText.gameObject.SetActive(state == WaveState.Break);
    }
    private void OnEnable()
    {
        _waveManager.WaveStarted += OnWaveStarted;
        _waveManager.StateChanged += OnStateChanged;
        _wallet.CoinsChanged += OnCoinsChanged;
    }

    private void OnDisable()
    {
        _waveManager.WaveStarted -= OnWaveStarted;
        _waveManager.StateChanged -= OnStateChanged;
        _wallet.CoinsChanged -= OnCoinsChanged;
    }

    void Start()
    {
        OnCoinsChanged(_wallet.Coins);
        OnStateChanged(_waveManager.State);
        _waveText.text = "";
    }

    void Update()
    {
        if (_waveManager.State == WaveState.Break)
        {
            _breakText.text = $"Next wave in { Mathf.CeilToInt(_waveManager.BreakTimeLeft)}";
        }
    }
}
