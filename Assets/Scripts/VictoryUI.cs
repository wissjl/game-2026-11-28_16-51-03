using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryUI : MonoBehaviour
{
    public BossHealth boss;
    public GameObject victoryPanel;
    public float delay = 3f;               // wait for the death animation
    public string mainMenuScene = "";      // leave empty until a menu exists

    void Start()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (boss != null) boss.OnDied += OnBossDied;
    }

    void OnDestroy()
    {
        if (boss != null) boss.OnDied -= OnBossDied;
    }

    void OnBossDied()
    {
        StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        yield return new WaitForSecondsRealtime(delay);

        // If the hero died in the meantime, Game Over wins
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.IsDead) yield break;

        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        Debug.Log("Restarting game...");        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Begin()
    {
        Time.timeScale = 1f;
        Debug.Log("Returning to the beginning...");
        SceneManager.LoadScene(0);
    }


    public void Exit()
    {
        Time.timeScale = 1f;
        Debug.Log("Exiting game...");
        Application.Quit();
    }
}