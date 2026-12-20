using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private GameObject _panel;
    [SerializeField] private GameObject _crosshair;
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(_mainMenuSceneName);
    }

    private void HandlePlayerDied()
    {
        _panel.SetActive(true);
        _crosshair.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _playerHealth.Died += HandlePlayerDied;
    }

    private void OnDisable()
    {
        _playerHealth.Died -= HandlePlayerDied;
    }
    
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
