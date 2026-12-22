using UnityEngine;

public class WhirlwindProjectile : SpellProjectile
{
    [SerializeField] private WhirlwindVortex _vortexPrefab;
    protected override void OnImpact(Collider other)
    {
        if (other.TryGetComponent(out Health health) && !health.IsDead)
        {
            base.OnImpact(other);
            Instantiate(_vortexPrefab, other.transform.position, Quaternion.identity);
        }
    }
}
