using UnityEngine;
using UnityEngine.AI;

public class EnemyPull : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Health _health;
    private float _pullEndTime;
    public bool IsPulled { get; private set; }
    public void ApplyPull(Vector3 center, float speed)
    {
        if (_health.IsDead)
        {
            return;
        }
        else
        {
            _agent.isStopped = true;
            IsPulled = true;
            _pullEndTime = Time.time + 0.1f;
            Vector3 toCenter = center - transform.position;
            toCenter.y = 0f;
            _agent.Move(Vector3.ClampMagnitude(toCenter, speed * Time.deltaTime));
        }
    }

    void Update()
    {
        if (IsPulled && Time.time >= _pullEndTime)
        {
            IsPulled = false;
            if (!_health.IsDead)
            {
                _agent.isStopped = false;
            }
        }
    }
}
