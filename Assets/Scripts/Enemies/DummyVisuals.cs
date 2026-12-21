using UnityEngine;

public class DummyVisuals : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _flashColor = Color.white;
    [SerializeField] Color _deadColor = Color.gray;
    [SerializeField] float _flashDuration = 0.1f;
    [SerializeField] float _destroyDelay = 1f;
    [SerializeField] private PoisonStatus _poison;
    [SerializeField] private Color _poisonFlashColor = new Color(0.6f, 1f, 0.2f);

    private Color _baseColor;
    private float _flashEndTime;
    private bool _flashing;

    private void OnPoisonTicked()
    {
        if (_health.IsDead)
        {
            return;
        }
        else
        {
            _renderer.material.color = _poisonFlashColor;
        }
    }
    private void Awake()
    {
        _baseColor = _renderer.material.color;
    }

    private void OnEnable()
    {
        _health.Damaged += OnDamaged;
        _health.Died += OnDied;
        if (_poison != null)
        {
            _poison.Ticked += OnPoisonTicked;
        }
    }

    private void OnDisable()
    {
        _health.Damaged -= OnDamaged;
        _health.Died -= OnDied;
        if (_poison != null)
        {
            _poison.Ticked -= OnPoisonTicked;
        }
    }

    private void OnDamaged(float amount)
    {
        _renderer.material.color = _flashColor;
        _flashEndTime = Time.time + _flashDuration;
        _flashing = true;
    }

    void Update()
    {
        if (_flashing && Time.time >= _flashEndTime)
        {
            _renderer.material.color = _baseColor;
            _flashing = false;
        }
    }
    
    private void OnDied()
    {
        _renderer.material.color = _deadColor;
        _flashing = false;
        Destroy(gameObject, _destroyDelay);
    }
}
