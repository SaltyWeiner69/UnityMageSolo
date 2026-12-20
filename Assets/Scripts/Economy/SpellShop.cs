using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class SpellShop : MonoBehaviour
{
    [SerializeField] private CoinWallet _wallet;
    [SerializeField] private SpellInventory _inventory;

    public bool TryBuy(SpellData spell)
    {
        if (_inventory.Owns(spell))
        {
            return false;
        }
        if (!_wallet.TrySpend(spell.Price))
        {
            return false;
        }
        _inventory.Add(spell);
        return true;
    }
}
