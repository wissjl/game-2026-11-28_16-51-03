using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverPanel;

    void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.OnDied += ShowGameOver;
    }

    void OnDestroy()
    {
        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.OnDied -= ShowGameOver;
    }

    void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;

        if (Inventory.Instance != null)
            Inventory.Instance.ResetAll();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Begin()
    {
        Time.timeScale = 1f;

        if (Inventory.Instance != null)
            Inventory.Instance.ResetAll();

        SceneManager.LoadScene(0);
    }


    public void Exit()
    {
        Time.timeScale = 1f;
        Debug.Log("Exiting game...");
        Application.Quit();
    }
}