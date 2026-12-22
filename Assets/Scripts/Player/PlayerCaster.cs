using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using System;

public class PlayerCaster : MonoBehaviour
{
    [SerializeField] private SpellInventory _inventory;
    private int _index;
    public SpellData CurrentSpell { get; private set; }
    public event Action<SpellData> SelectedChanged;
    public event Action<SpellData> SpellCast;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _maxAimDistance = 100f;
    private InputSystem_Actions _actions;
    private readonly Dictionary<SpellData, float> _nextCastTimes = new Dictionary<SpellData, float>();
    private float NextCastTime => CurrentSpell != null && _nextCastTimes.TryGetValue(CurrentSpell, out float time) ? time : 0f;


    private void Awake()
    {
        _actions = new InputSystem_Actions();
        _inventory.OwnedChanged += OnOwnedChanged;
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
        _inventory.OwnedChanged -= OnOwnedChanged;
    }

    public float CooldownProgress => CurrentSpell == null || CurrentSpell.Cooldown <= 0f ? 1f : Mathf.Clamp01(1f - (NextCastTime - Time.time) / CurrentSpell.Cooldown);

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

        if (_actions.Player.Attack.IsPressed() && Time.time >= NextCastTime){
            Vector3 aimPoint = _cameraTransform.position + _cameraTransform.forward * _maxAimDistance;
            if (Physics.Raycast(_cameraTransform.position, _cameraTransform.forward, out RaycastHit hit, _maxAimDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                aimPoint = hit.point;
            }
            Quaternion aimRotation = Quaternion.LookRotation(aimPoint - _firePoint.position);

            Instantiate(CurrentSpell.Prefab, _firePoint.position, aimRotation);
            _nextCastTimes[CurrentSpell] = Time.time + CurrentSpell.Cooldown;
            SpellCast?.Invoke(CurrentSpell);
        }
    }

    private void OnOwnedChanged()
    {
        _index = _inventory.GetHotbar().IndexOf(CurrentSpell);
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
        SelectedChanged?.Invoke(CurrentSpell);
    }
    private void Start()
    {
        Select(0);
    }

    
}
