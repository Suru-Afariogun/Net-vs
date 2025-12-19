using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    private bool gameEnded;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        Time.timeScale = 1f;
    }

    public void PlayerDied()
    {
        if (gameEnded) return;

        gameEnded = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void EnemyDied()
    {
        if (gameEnded) return;

        gameEnded = true;
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // UI BUTTONS
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
