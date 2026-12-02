using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public HealthConfig config;
    public int currentHealth;

    public event Action<int> OnHealthChanged;

    private bool isDead = false;

    void Start()
    {
        if (config != null)
        {
            currentHealth = config.maxHealth;
        }
        else
        {
            Debug.LogWarning(gameObject.name + " has no HealthConfig assigned.");
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Destroy(gameObject);
    }
}