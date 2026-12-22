using UnityEngine;

public class WhirlwindVortex : MonoBehaviour
{
    [SerializeField] private float _radius = 6f;
    [SerializeField] private float _duration = 3f;
    [SerializeField] private float _pullSpeed = 6f;
    [SerializeField] private LayerMask _enemyMask;

    void Start()
    {
        Destroy(gameObject, _duration);
    }

    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, _radius, _enemyMask, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out EnemyPull pull))
            {
                pull.ApplyPull(transform.position, _pullSpeed);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
