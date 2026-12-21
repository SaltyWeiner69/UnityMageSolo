using UnityEngine;

public class ExplodingProjectile : SpellProjectile
{
    [SerializeField] private float _radius = 3f;
    [SerializeField] private LayerMask _damageMask;
    [SerializeField] private GameObject _explosionEffect;
    protected virtual void AffectTarget(Health health)
    {
        health.TakeDamage(_damage);
    }
    protected override void OnImpact(Collider other)
    {
        Instantiate(_explosionEffect, transform.position, Quaternion.identity);
        Collider[] hits = Physics.OverlapSphere(transform.position, _radius, _damageMask, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out Health health))
            {
                AffectTarget(health);
            }
        }
    }
}
