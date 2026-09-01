using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int LastDamage { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        LastDamage = damage;
        currentHealth -= damage;

        Kill();
    }

    private void Kill()
    {
        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
            Debug.Log($"{gameObject.name} dead");
        }
    }
}
