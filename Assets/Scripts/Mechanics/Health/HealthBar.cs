using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image fill;
    [SerializeField] private Transform body;

    private void Update()
    {
        ApplyHealth();
    }

    private void ApplyHealth()
    {
        fill.fillAmount = (float)health.CurrentHealth / health.MaxHealth;
    }
}
