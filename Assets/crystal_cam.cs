
using UnityEngine;
using Unity.Cinemachine;

public class crystal_cam : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineCamera gameplay_cam;
    public CinemachineCamera forge_cam;
    public CinemachineCamera crystal_camera;

    [Header("Player")]
    public Move playerMovement;

    [Header("Puzzle")]
    public PuzzleManager puzzleManager;

    private bool triggered = false;

    public void focus_On_Crystal()
    {
        crystal_camera.Priority = 20;
        gameplay_cam.Priority = 10;
        forge_cam.Priority = 0;
    }

    public void focus_On_Gameplay()
    {
        crystal_camera.Priority = 0;
        gameplay_cam.Priority = 20;
        forge_cam.Priority = 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || triggered)
            return;

        triggered = true;

        playerMovement = other.GetComponent<Move>();

        // Stop the player.
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Stop the player's animation.
        Animator anim = other.GetComponent<Animator>();

        if (anim != null)
        {
            anim.SetInteger("ani", 0);
        }

        // Focus the Crystal Temple camera.
        focus_On_Crystal();

        // Start the puzzle.
        if (puzzleManager != null)
        {
            puzzleManager.StartGame();
        }
        else
        {
            Debug.LogError("PuzzleManager is not assigned!");
        }
    }

    // Called when the puzzle is completed.
    public void ReturnToGameplay()
    {
        focus_On_Gameplay();

        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }
    }
}
