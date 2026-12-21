using UnityEngine;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] PauseController _pause;
    [SerializeField] WaveManager _waveManager;
    [SerializeField] GameObject _pausePanel;
    [SerializeField] GameObject _shopButton;
    [SerializeField] GameObject _shopPanel;

    private void OnPausedChanged(bool paused)
    {
        _pausePanel.SetActive(paused);
        if (paused)
        {
            _shopButton.SetActive(_waveManager.State == WaveState.Break);
        }
        if (!paused)
        {
            _shopPanel.SetActive(false);
        }
    }
    private void OnEnable()
    {
        _pause.PausedChanged += OnPausedChanged;
    }

    private void OnDisable()
    {
        _pause.PausedChanged -= OnPausedChanged;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
