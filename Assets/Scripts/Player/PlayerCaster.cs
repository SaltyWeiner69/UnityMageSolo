using UnityEngine;

public class PlayerCaster : MonoBehaviour
{
    [SerializeField] private SpellProjectile _boltPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.4f;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _maxAimDistance = 100f;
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

    void Update()
    {
        if (_actions.Player.Attack.IsPressed() && Time.time >= _nextCastTime){
            Vector3 aimPoint = _cameraTransform.position + _cameraTransform.forward * _maxAimDistance;
            if (Physics.Raycast(_cameraTransform.position, _cameraTransform.forward, out RaycastHit hit, _maxAimDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                aimPoint = hit.point;
            }
            Quaternion aimRotation = Quaternion.LookRotation(aimPoint - _firePoint.position);

            Instantiate(_boltPrefab, _firePoint.position, aimRotation);
            _nextCastTime = Time.time + _cooldown;
        }
    }
}
