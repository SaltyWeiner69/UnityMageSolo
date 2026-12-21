using UnityEngine;

public class PoisonCloud : MonoBehaviour
{
    [SerializeField] private float _radius = 3f;
    [SerializeField] private float _lifetime = 4f;
    [SerializeField] private float _tickInterval = 0.5f;
    [SerializeField] private float _tickDamage = 4f;
    [SerializeField] private float _poisonDuration = 2f;
    [SerializeField] private LayerMask _enemyMask;
    private float _nextPulseTime;

    private void Pulse()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, _radius, _enemyMask, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out PoisonStatus poison))
            {
                poison.Apply(_tickDamage, _tickInterval, _poisonDuration);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
    void Start()
    {
        Destroy(gameObject, _lifetime);
        _nextPulseTime = Time.time;
    }

    void Update()
    {
        if (Time.time >= _nextPulseTime)
        {
            Pulse();
            _nextPulseTime += _tickInterval;
        }
    }
}
