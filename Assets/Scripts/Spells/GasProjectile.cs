using UnityEngine;

public class GasProjectile : SpellProjectile
{
    [SerializeField] private PoisonCloud _cloudPrefab;
    protected override void OnImpact(Collider other)
    {
        Instantiate(_cloudPrefab, transform.position, Quaternion.identity);
    }
}
