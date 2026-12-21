using UnityEngine;
[RequireComponent(typeof(Rigidbody))]

public class SpellProjectile : MonoBehaviour
{
    [SerializeField] private float _speed = 25f;
    [SerializeField] private float _lifetime = 3f;
    [SerializeField] protected float _damage = 10f;
    [SerializeField] private float _upwardSpeed = 0f;

    protected virtual void OnImpact(Collider other)
    {
        if (other.TryGetComponent(out Health health))
        {
            health.TakeDamage(_damage);
        }
    }

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed + Vector3.up * _upwardSpeed;
        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        OnImpact(other);
        Destroy(gameObject);
    }
}
