using UnityEngine;
using UnityEngine.AI;

public class EnemyShoot : MonoBehaviour
{
    [SerializeField] private GameObject _boltPrefab;
    [SerializeField] private float _shootRange = 15f;
    [SerializeField] private float _keepDistance = 12f;
    [SerializeField] private float _approachDistance = 1.5f;
    [SerializeField] private float _shootCooldown = 2f;
    [SerializeField] private LayerMask _obstacleMask;
    [SerializeField] private Health _targetHealth;
    private Health _health;
    private NavMeshAgent _agent;
    private FreezeStatus _freeze;
    private float _cooldownTimer;

    public void SetTarget(Health targetHealth)
    {
        _targetHealth = targetHealth;
    }

    private void Awake()
    {
        _health = GetComponent<Health>();
        _agent = GetComponent<NavMeshAgent>();
        _freeze = GetComponent<FreezeStatus>();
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

    private void Shoot(Vector3 toTarget)
    {
        Instantiate(_boltPrefab, transform.position, Quaternion.LookRotation(toTarget));
        _cooldownTimer = _shootCooldown;
    }

    void Update()
    {
        if (_freeze != null && _freeze.IsFrozen)
        {
            return;
        }
        if (_targetHealth == null || _targetHealth.IsDead)
        {
            return;
        }
        _cooldownTimer -= Time.deltaTime;
        Vector3 targetPosition = _targetHealth.transform.position;
        bool canSee = !Physics.Linecast(transform.position, targetPosition, _obstacleMask, QueryTriggerInteraction.Ignore);
        _agent.stoppingDistance = canSee ? _keepDistance : _approachDistance;
        Vector3 toTarget = targetPosition - transform.position;
        if (_cooldownTimer <= 0f && canSee && toTarget.sqrMagnitude <= _shootRange * _shootRange)
        {
            Shoot(toTarget);
        }
    }
}
