
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelExit : MonoBehaviour
{
    [Header("Level Settings")]
    public string nextLevelName = "level3";

    [Header("Transition")]
    public float transitionDelay = 1f;

    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTransitioning)
            return;

        // Only the sworded player can finish the level.
        if (other.GetComponent<MoveSword>() == null)
            return;

        isTransitioning = true;

        StartCoroutine(LoadNextLevel());
    }

    private IEnumerator LoadNextLevel()
    {
        Debug.Log("Level completed!");

        // Wait before loading the next level.
        yield return new WaitForSeconds(transitionDelay);

        SceneManager.LoadScene(2);
    }
}
