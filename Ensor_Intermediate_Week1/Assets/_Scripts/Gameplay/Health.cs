using System.Diagnostics;
using UnityEngine;

public class Health : MonoBehaviour
{
    public HealthConfig config;
    public int currentHealth;

    void Start()
    {
        if (config != null)
        {
            currentHealth = config.maxHealth;
        }
        else
        {
            UnityEngine.Debug.LogWarning(gameObject.name + " has no HealthConfig assigned.");
        }
    }

    void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
