using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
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
