using UnityEngine;
[RequireComponent(typeof(Rigidbody))]

public class SpellProjectile : MonoBehaviour
{
    [SerializeField] private float _speed = 25f;
    [SerializeField] private float _lifetime = 3f;
    [SerializeField] protected float _damage = 10f;
    [SerializeField] private float _upwardSpeed = 0f;
    [SerializeField] private float _spreadAngle = 0f;
    [SerializeField] private int _pierceCount = 0;
    private int _pierced;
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
        if (_spreadAngle > 0f)
        {
            transform.rotation *= Quaternion.Euler(Random.Range(-_spreadAngle, _spreadAngle), Random.Range(-_spreadAngle, _spreadAngle), 0f);
        }
        _rigidbody.linearVelocity = transform.forward * _speed + Vector3.up * _upwardSpeed;
        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        OnImpact(other);
        if (_pierced < _pierceCount && other.TryGetComponent(out Health _))
        {
            _pierced++;
            return;
        }
        foreach (TrailDetacher trail in GetComponentsInChildren<TrailDetacher>())
        {
            trail.Detach();
        }
        Destroy(gameObject);
    }
}
