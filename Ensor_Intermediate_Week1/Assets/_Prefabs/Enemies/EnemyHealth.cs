using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 50;

    public int health;

    void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log(gameObject.name + " took " + damage + " damage");

        if (health <= 0)
        {
            Debug.Log(gameObject.name + "died");
            Destroy(gameObject);
        }
    }
}
