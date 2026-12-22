using UnityEngine;

[CreateAssetMenu(fileName = "NewSpell", menuName = "Mage/Spell")]
public class SpellData : ScriptableObject
{
    [field: SerializeField] public string Id { get; private set; }
    [field: SerializeField] public string DisplayName { get; private set; }
    [field: SerializeField] public int Price { get; private set; }
    [field: SerializeField] public float Cooldown { get; private set; }
    [field: SerializeField] public SpellProjectile Prefab { get; private set; }
    [field: SerializeField] public Color GlowColor { get; private set; } = Color.white;
}
