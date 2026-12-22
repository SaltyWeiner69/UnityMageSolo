using TMPro;
using UnityEngine;

public class WaveHUD : MonoBehaviour
{
    [SerializeField] WaveManager _waveManager;
    [SerializeField] CoinWallet _wallet;
    [SerializeField] TMP_Text _waveText;
    [SerializeField] TMP_Text _coinText;
    [SerializeField] TMP_Text _breakText;
    [SerializeField] float _bannerDuration = 2f;
    private float _bannerTimeLeft;


    private void OnWaveStarted(int wave)
    {
        _waveText.text = $"Wave {wave}";
        _waveText.gameObject.SetActive(true);
        _bannerTimeLeft = _bannerDuration;
    }

    private void OnCoinsChanged(int coins)
    {
        _coinText.text = $"Coins {coins}";
    }

    private void OnStateChanged(WaveState state)
    {
        _breakText.gameObject.SetActive(state == WaveState.Break);
        if( state == WaveState.Stopped)
        {
            _waveText.gameObject.SetActive(false);
            _coinText.gameObject.SetActive(false);
          
        }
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
        _waveText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (_waveManager.State == WaveState.Break)
        {
            _breakText.text = $"Press Esc to Shop! Next round in {Mathf.CeilToInt(_waveManager.BreakTimeLeft)}";
        }
        if (_bannerTimeLeft > 0f)
        {
            _bannerTimeLeft -= Time.deltaTime;
            if (_bannerTimeLeft <= 0f)
            {
                _waveText.gameObject.SetActive(false);
            }
        }
    }
}
