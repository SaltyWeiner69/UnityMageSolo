using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private TMP_Text _buyLabel;
    [SerializeField] private Button _buyButton;

    private SpellData _spell;
    private SpellShop _shop;
    private SpellInventory _inventory;
    private CoinWallet _wallet;
   
    public void Setup(SpellData spell,SpellShop shop, SpellInventory inventory, CoinWallet wallet)
    {
        _spell = spell;
        _shop = shop;
        _inventory = inventory;
        _wallet = wallet;
        _nameText.text = spell.DisplayName;
        _priceText.text = $"{spell.Price} coins";
        _buyButton.onClick.AddListener(OnBuyClicked);
        Refresh();
    }

    private void OnBuyClicked()
    {
        _shop.TryBuy(_spell);
    }

    public void Refresh()
    {
        bool owned = _inventory.Owns(_spell);
        _buyButton.interactable = !owned && _wallet.Coins >= _spell.Price;
        _buyLabel.text = owned ? "Owned" : "Buy";
    }
}
