using UnityEngine;
using System.Collections.Generic;
public class ShopUI : MonoBehaviour
{
    [SerializeField] SpellCatalog _catalog;
    [SerializeField] SpellShop _shop;
    [SerializeField] SpellInventory _inventory;
    [SerializeField] CoinWallet _wallet;
    [SerializeField] ShopRowUI _rowPrefab;
    [SerializeField] Transform _rowContainer;

    private List<ShopRowUI> _rows = new List<ShopRowUI>();
    private void Awake()
    {
        foreach (SpellData spell in _catalog.Spells)
        {
            ShopRowUI row = Instantiate(_rowPrefab, _rowContainer);
            row.Setup(spell, _shop, _inventory, _wallet);
            _rows.Add(row);
        }
    }

    private void RefreshAll()
    {
        foreach (ShopRowUI row in _rows)
        {
            row.Refresh();
        }
    }

    private void OnEnable()
    {
        _wallet.CoinsChanged += OnCoinsChanged;
        _inventory.OwnedChanged += RefreshAll;
        RefreshAll();
    }

    private void OnDisable()
    {
        _wallet.CoinsChanged -= OnCoinsChanged;
        _inventory.OwnedChanged -= RefreshAll;
    }

    private void OnCoinsChanged(int coins)
    {
        RefreshAll();
    }

}
