using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private Health _health;
    private PlayerMovement _movement;
    private PlayerCaster _caster;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<PlayerMovement>();
        _caster = GetComponent<PlayerCaster>();
    }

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
        _movement.enabled = false;
        _caster.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
