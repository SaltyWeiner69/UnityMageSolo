using UnityEngine;
[RequireComponent(typeof(Rigidbody))]

public class SpellProjectile : MonoBehaviour
{
    [SerializeField] private float _speed = 25f;
    [SerializeField] private float _lifetime = 3f;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
