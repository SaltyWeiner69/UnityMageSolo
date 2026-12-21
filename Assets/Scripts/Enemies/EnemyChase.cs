using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]

public class EnemyChase : MonoBehaviour
{
    private FreezeStatus _freeze;
    private float _baseSpeed;
    private NavMeshAgent _agent;
    private Health _health;
    [SerializeField] private Transform _target;
    [SerializeField] private float _repathInterval = 0.25f;
    private float _repathTimer;

    public void SetTarget(Transform target)
    {
        _target = target;
        _repathTimer = 0f;
    }

    private void Awake()
    {
        _freeze = GetComponent<FreezeStatus>();
        _agent = GetComponent<NavMeshAgent>();
        _baseSpeed = _agent.speed;
        _health = GetComponent<Health>();
    }

    private void HandleDied()
    {
        _agent.isStopped = true;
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
        if (_freeze != null)
        {
            _agent.speed = _baseSpeed * _freeze.SpeedMultiplier;
            if (_freeze.IsFrozen) _agent.velocity = Vector3.zero;
        }
        if (_target == null)
        {
            return;
        }
        _repathTimer -= Time.deltaTime;
        if (_repathTimer <= 0)
        {
            _agent.SetDestination(_target.position);
            _repathTimer = _repathInterval;
        }
    }
}
