using System;
using System.Collections.Generic;
using UnityEngine;

public class SpellInventory : MonoBehaviour
{
    [SerializeField] private SpellCatalog _catalog;
    [SerializeField] private SpellData _starterSpell;
    private List<SpellData> _owned = new List<SpellData>();
    public event Action OwnedChanged;

    private void Awake()
    {
        SaveData data = SaveSystem.Load();
        foreach (string id in data.OwnedSpellIds)
        {
            SpellData spell = _catalog.FindById(id);
            if (spell != null)
            {
                _owned.Add(spell);
            }
        }
        if (!_owned.Contains(_starterSpell))
        {
            _owned.Add(_starterSpell);
        }
    }
    public bool Owns(SpellData spell)
    {
        return _owned.Contains(spell);
    }

    private void SaveOwned()
    {
        SaveData data = SaveSystem.Load();
        data.OwnedSpellIds.Clear();
        foreach (SpellData spell in _owned)
        {
            data.OwnedSpellIds.Add(spell.Id);
        }
        SaveSystem.Save(data);
    }

    public void Add(SpellData spell){
        if (_owned.Contains(spell))
        {
            return;
        }
        _owned.Add(spell);
        SaveOwned();
        OwnedChanged?.Invoke();
    }
    
    public List<SpellData> GetHotbar()
    {
        List<SpellData> hotbar = new List<SpellData>();
        foreach (SpellData spell in _catalog.Spells)
        {
            if (Owns(spell))
            {
                hotbar.Add(spell);
            }
        }
        return hotbar;
    }
}
