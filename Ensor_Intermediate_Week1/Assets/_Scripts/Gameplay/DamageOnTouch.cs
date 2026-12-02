using UnityEngine;

public class DamageOnTouch : MonoBehaviour
{
    public int damageAmount = 10;

    void OnCollisionEnter(Collision collision)
    {
        // 1. Enemy solid impact hits Player
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.currentHealth -= damageAmount;
                Debug.Log("Player Hit! Health: " + playerHealth.currentHealth);
            }
        }

        // 2. Solid Rock projectile hits Enemy
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.health -= damageAmount;
                Debug.Log(" Enemy hit! Health Enemy HP left: " + enemyHealth.health);
            }
        }
    }
}
