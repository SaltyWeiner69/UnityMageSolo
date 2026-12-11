using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _attackRange = 1.5f;
    [SerializeField] private float _attackCooldown = 1f;
    [SerializeField] private Health _targetHealth;
    private Health _health;
    private float _cooldownTimer;
    public void SetTarget(Health targetHealth)
    {
        _targetHealth = targetHealth;
    }

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void HandleDied()
    {
        enabled = false;
    }

    private void OnEnable()
    {
        _health.Died += HandleDied;
    }

    private void OnDisable()
    {
        _health.Died -= HandleDied;
    }

    void Update()
    {
        if (_targetHealth == null || _targetHealth.IsDead)
        {
            return;
        }
        _cooldownTimer -= Time.deltaTime;
        if (_cooldownTimer <= 0 && (_targetHealth.transform.position - transform.position).sqrMagnitude <= _attackRange * _attackRange){
            _targetHealth.TakeDamage(_damage);
            _cooldownTimer = _attackCooldown;
        }
    }
}
