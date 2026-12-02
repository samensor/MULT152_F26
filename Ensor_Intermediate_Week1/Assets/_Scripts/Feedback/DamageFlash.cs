using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    public Health health;
    public Renderer targetRenderer;
    public Color flashColor = Color.red;
    public float flashDuration = 0.1f;

    Color originalColor;

    void Start()
    {
        if (targetRenderer != null)
        {
            originalColor = targetRenderer.material.color;
        }
    }

    void OnEnable()
    {
        if (health != null)
        {
            health.OnHealthChanged += Flash;
        }
    }

    void OnDisable()
    {
        if (health != null)
        {
            health.OnHealthChanged -= Flash;
        }
    }

    void Flash(int currentHealth)
    {
        if (currentHealth > 0)
        {
            StopAllCoroutines();
            StartCoroutine(FlashRoutine());
        }
    }

    System.Collections.IEnumerator FlashRoutine()
    {
        targetRenderer.material.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        targetRenderer.material.color = originalColor;
    }
}
