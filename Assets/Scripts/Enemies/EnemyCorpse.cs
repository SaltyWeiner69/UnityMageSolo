using UnityEngine;

public class EnemyCorpse : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Collider _collider;

    private void OnEnable()
    {
        _health.Died += HandleDied;
    }

    private void OnDisable()
    {
        _health.Died -= HandleDied;
    }

    private void HandleDied()
    {
        _collider.enabled = false;
    }
}
