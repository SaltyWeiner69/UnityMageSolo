using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private GameObject _panel;

    private void HandlePlayerDied()
    {
        _panel.SetActive(true);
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
