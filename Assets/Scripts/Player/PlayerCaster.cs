using UnityEngine;

public class PlayerCaster : MonoBehaviour
{
    [SerializeField] private SpellProjectile _boltPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.4f;
    private InputSystem_Actions _actions;
    private float _nextCastTime;

    private void Awake()
    {
        _actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _actions.Player.Enable();
    }

    private void OnDisable()
    {
        _actions.Player.Disable();
    }

    private void OnDestroy()
    {
        _actions.Dispose();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_actions.Player.Attack.IsPressed() && Time.time >= _nextCastTime){
            Instantiate(_boltPrefab, _firePoint.position, _firePoint.rotation);
            _nextCastTime = Time.time + _cooldown;
        }
    }
}
