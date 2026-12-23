using UnityEngine;
using System;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 30f;
    [SerializeField] private UnityEvent _onDamaged;
    [SerializeField] private UnityEvent _onDied;
    public float CurrentHealth { get; private set; } //c++ getter basically
    public float MaxHealth => _maxHealth;
    public bool IsDead => CurrentHealth <= 0f; //ok its kinda advanced how i wrote it cause im trying it out, but is dead is true when currenthealth at or below 0
    public event Action<float> Damaged;
    public event Action Died;

    private void Awake()
    {
        CurrentHealth = _maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) {
            return;
        }
        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0f);
        Damaged?.Invoke(amount);
        _onDamaged.Invoke();
        if (IsDead)
        {
            Died?.Invoke();
            _onDied.Invoke();
        }
    }
}
