using UnityEngine;

public class ChillProjectile : SpellProjectile
{
    [SerializeField] private float _chillPerHit = 0.08f;
    protected override void OnImpact(Collider other)
    {
        base.OnImpact(other);
        if (other.TryGetComponent(out FreezeStatus freeze))
        {
            freeze.AddChill(_chillPerHit);
        }
    }
}
