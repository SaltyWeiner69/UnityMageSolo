using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;

public class PlayerCaster : MonoBehaviour
{
    [SerializeField] private SpellInventory _inventory;
    private int _index;
    public SpellData CurrentSpell { get; private set; }

    [SerializeField] private Transform _firePoint;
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
        for (int i = 0; i < 9; i++)
        {
            if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame) Select(i);
        }
        float scroll = Mouse.current.scroll.ReadValue().y;
        int count = _inventory.GetHotbar().Count;
        if (scroll > 0f) Select((_index + 1) % count);
        if (scroll < 0f) Select((_index - 1 + count) % count);

        if (_actions.Player.Attack.IsPressed() && Time.time >= _nextCastTime){
            Vector3 aimPoint = _cameraTransform.position + _cameraTransform.forward * _maxAimDistance;
            if (Physics.Raycast(_cameraTransform.position, _cameraTransform.forward, out RaycastHit hit, _maxAimDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                aimPoint = hit.point;
            }
            Quaternion aimRotation = Quaternion.LookRotation(aimPoint - _firePoint.position);

            Instantiate(CurrentSpell.Prefab, _firePoint.position, aimRotation);
            _nextCastTime = Time.time + CurrentSpell.Cooldown;
        }
    }

    private void Select(int index)
    {
        List<SpellData> hotbar = _inventory.GetHotbar();
        if (index < 0 || index >= hotbar.Count)
        {
            return;
        }
        _index = index;
        CurrentSpell = hotbar[index];
    }
    private void Start()
    {
        Select(0);
    }

    
}
