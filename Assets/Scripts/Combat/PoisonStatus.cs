using UnityEngine;
using System;
public class PoisonStatus : MonoBehaviour
{
    [SerializeField] private Health _health;
    public bool IsPoisoned { get; private set; }
    public event Action Ticked;
    public event Action<bool> PoisonedChanged;
    private float _tickDamage;
    private float _tickInterval;
    private float _endTime;
    private float _nextTickTime;
    
    private void SetPoisoned(bool value)
    {
        IsPoisoned = value;
        PoisonedChanged?.Invoke(value);
    }
    public void Apply(float tickDamage, float tickInterval, float duration)
    {
        if (_health.IsDead)
        {
            return;
        }
        _tickDamage = tickDamage;
        _tickInterval = tickInterval;
        _endTime = Time.time + duration;
        if (!IsPoisoned)
        {
            _nextTickTime = Time.time + tickInterval;
            SetPoisoned(true);
        }
    }

    void Update()
    {
        if (!IsPoisoned)
        {
            return;
        }
        if (Time.time >= _nextTickTime)
        {
            _health.TakeDamage(_tickDamage);
            Ticked?.Invoke();
            _nextTickTime += _tickInterval;
        }
        if (Time.time >= _endTime || _health.IsDead)
        {
            SetPoisoned(false);
        }
    }
}
