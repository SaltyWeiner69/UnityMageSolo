using Mono.Cecil;
using UnityEngine;

public class ExplodingProjectile : SpellProjectile
{
    [SerializeField] private float _radius = 3f;
    [SerializeField] private LayerMask _damageMask;
    [SerializeField] private GameObject _explosionEffect;
    [SerializeField] private LayerMask _knockbackMask;
    [SerializeField] private float _knockbackRadius = 2.5f;
    [SerializeField] private float _knockbackForce = 11f;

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
        Collider[] pushed = Physics.OverlapSphere(transform.position, _knockbackRadius, _knockbackMask, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in pushed)
        {
            if (hit.TryGetComponent(out IKnockbackable target))
            {
                target.ApplyKnockback((hit.bounds.center - transform.position).normalized * _knockbackForce);
            }
        }
    }
}
