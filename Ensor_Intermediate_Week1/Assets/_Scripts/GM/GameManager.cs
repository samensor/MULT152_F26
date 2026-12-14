using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("GM Settings")]
    public static GameManager Instance;
    public GameObject winText;
    public GameObject loseText;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        if (winText != null)
            winText.SetActive(false);

        if (loseText != null)
            loseText.SetActive(false);
    }

    private void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            winText.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }

        if (GameObject.FindGameObjectsWithTag("Player").Length == 0)
        {
            loseText.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
