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
        MoveHealthBar();
    }

    private void ApplyHealth()
    {
        fill.fillAmount = (float)health.CurrentHealth / health.MaxHealth;
    }

    private void MoveHealthBar()
    {
        transform.position = body.position + new Vector3(0f, 1f, 0f);
    }
}
