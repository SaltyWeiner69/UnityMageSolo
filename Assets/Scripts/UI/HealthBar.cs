using UnityEngine;
using UnityEngine.UI;
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Image _fill;
    private void Refresh()
    {
        _fill.fillAmount = _health.CurrentHealth / _health.MaxHealth;
    }

   private void HandleDamaged(float amount)
    {
        Refresh();
    }

    private void OnEnable()
    {
        _health.Damaged += HandleDamaged;
    }

    private void OnDisable()
    {
        _health.Damaged -= HandleDamaged;
    }


    void Start()
    {
        Refresh();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
