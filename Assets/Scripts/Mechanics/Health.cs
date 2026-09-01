using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private Image fill;
    [SerializeField] private Transform healthBar;
    [SerializeField] private Transform body;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int LastDamage { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        fill.fillAmount = (float)currentHealth / maxHealth;
        healthBar.transform.position = body.transform.position + new Vector3(0f, 2f, 0f);
    }

    public void TakeDamage(int damage)
    {
        LastDamage = damage;
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
            Debug.Log($"{gameObject.name} dead");
        }
        else
            Debug.Log($"Current health <color=green>{currentHealth}</color> of entity <color=white>{gameObject.name}</color>, <color=red>{damage}</color> damage was dealt");
    }
}
