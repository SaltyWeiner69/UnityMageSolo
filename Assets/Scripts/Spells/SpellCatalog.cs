using UnityEngine;
[CreateAssetMenu(fileName = "SpellCatalog", menuName = "Mage/Spell Catalog")]

public class SpellCatalog : ScriptableObject
{
    [field: SerializeField] public SpellData[] Spells { get; private set; }
    public SpellData FindById(string id)
    {
        foreach (SpellData spell in Spells)
        {
            if (spell.Id == id)
            {
                return spell;
            }
        }
        return null;
    }

}
