using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpellHUD : MonoBehaviour
{
    [SerializeField] private PlayerCaster _caster;
    [SerializeField] private SpellInventory _inventory;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private GameObject _scrollHint;
    [SerializeField] private Image _cooldownFill;

    private void OnSelectedChanged(SpellData spell)
    {
        _nameText.text = spell.DisplayName;
    }

    private void RefreshHint()
    {
        _scrollHint.SetActive(_inventory.GetHotbar().Count > 1);
    }

    private void OnEnable()
    {
        _caster.SelectedChanged += OnSelectedChanged;
        _inventory.OwnedChanged += RefreshHint;
    }

    private void OnDisable()
    {
        _caster.SelectedChanged -= OnSelectedChanged;
        _inventory.OwnedChanged -= RefreshHint;
    }

    void Start()
    {
        if (_caster.CurrentSpell != null)
        {
            OnSelectedChanged(_caster.CurrentSpell);
        }
        RefreshHint();
    }

    void Update()
    {
        _cooldownFill.fillAmount = _caster.CooldownProgress;
    }
}
