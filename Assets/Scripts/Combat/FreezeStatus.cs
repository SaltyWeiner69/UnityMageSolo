using System;
using UnityEngine;

public class FreezeStatus : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private float _maxSlow = 0.6f;
    [SerializeField] private float _frozenDuration = 2f;
    [SerializeField] private float _decayPerSecond = 0.5f;
    [SerializeField] private float _decayDelay = 0.5f;

    public float Chill { get; private set; }
    public bool IsFrozen { get; private set; }
    public float SpeedMultiplier => IsFrozen ? 0f : 1f - Chill * _maxSlow;
    public event Action<bool> FrozenChanged;
    private float _frozenEndTime;
    private float _lastHitTime;

    public void AddChill(float amount)
    {
        if (_health.IsDead || IsFrozen)
        {
            return;
        }
        Chill = Mathf.Clamp01(Chill + amount);
        _lastHitTime = Time.time;
        if (Chill >= 1f)
        {
            IsFrozen = true;
            _frozenEndTime = Time.time + _frozenDuration;
            FrozenChanged?.Invoke(true);
        }
    }

    void Update()
    {
        if (IsFrozen && Time.time >= _frozenEndTime)
        {
            IsFrozen = false;
            Chill = 0;
            FrozenChanged?.Invoke(false);
            return;
        }
        if (!IsFrozen && Chill > 0f && Time.time - _lastHitTime >= _decayDelay)
        {
            Chill = Mathf.Max(0f, Chill - _decayPerSecond * Time.deltaTime);
        }
    }
}
