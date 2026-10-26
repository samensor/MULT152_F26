using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Health playerHealth;
    public GameObject loseText;

    // Pause Fields
    bool isPaused;
    public GameObject pauseText;

    // Win Fields
    public GameObject winText;

    bool restartPressed;

    public void OnRestart(InputAction.CallbackContext context)
    {
        if (context.performed)
            restartPressed = true;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
            TogglePause();
    }

    void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    void Update()
    {
        // Keep the Pause UI text updated based on state
        pauseText.SetActive(isPaused);

        // Win Condition: Check if all enemies are defeated
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            winText.SetActive(true);
            Time.timeScale = 0f;
        }

        // Lose Condition: Check if player health hits 0
        if (playerHealth.currentHealth <= 0)
        {
            loseText.SetActive(true);
            Time.timeScale = 0f;

            if (restartPressed)
            {
                RestartLevel();
            }
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
