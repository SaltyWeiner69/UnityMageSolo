using UnityEngine;
[RequireComponent(typeof(Rigidbody))]

public class SpellProjectile : MonoBehaviour
{
    [SerializeField] private float _speed = 25f;
    [SerializeField] private float _lifetime = 3f;
    [SerializeField] private float _damage = 10f;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Health health))
        {
            health.TakeDamage(_damage);
        }
        Destroy(gameObject);
    }
}
