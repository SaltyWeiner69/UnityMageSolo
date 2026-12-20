using TMPro;
using UnityEngine;

public class CoinLabel : MonoBehaviour
{
    [SerializeField] private CoinWallet _wallet;
    [SerializeField] private TMP_Text _text;

    private void OnCoinsChanged(int coins)
    {
        _text.text = $"Coins {coins}";
    }

    private void OnEnable()
    {
        _wallet.CoinsChanged += OnCoinsChanged;
    }

    private void OnDisable()
    {
        _wallet.CoinsChanged -= OnCoinsChanged;
    }

    void Start()
    {
        OnCoinsChanged(_wallet.Coins);
    }
}
