using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [SerializeField] PlayerMovement _movement;
    [SerializeField] PlayerCaster _caster;
    [SerializeField] WaveManager _waveManager;

    public bool IsPaused { get; private set; }
    public event Action<bool> PausedChanged;

    public void Paused()
    {
        if (_waveManager.State == WaveState.Stopped)
        {
            return;
        }
        Time.timeScale = 0;
        _movement.enabled = false;
        _caster.enabled = false;
        IsPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PausedChanged?.Invoke(true);
    }

    public void Resume()
    {
        if (_waveManager.State == WaveState.Stopped)
        {
            return;
        }
        Time.timeScale = 1;
        _movement.enabled = true;
        _caster.enabled = true;
        IsPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PausedChanged?.Invoke(false);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsPaused)
            {
                Resume();
            }
            else Paused();
        }

    }
}
