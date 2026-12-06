
using UnityEngine;
using Unity.Cinemachine;

public class crystal_cam : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineCamera gameplay_cam;
    public CinemachineCamera forge_cam;
    public CinemachineCamera crystal_camera;

    [Header("Players")]
    public GameObject normalPlayer;
    public GameObject swordPlayer;

    [Header("Puzzle")]
    public PuzzleManager puzzleManager;

    private Move playerMovement;
    private bool triggered = false;

    private void Start()
    {
        if (swordPlayer != null)
            swordPlayer.SetActive(false);
    }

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

        if (playerMovement != null)
            playerMovement.enabled = false;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        Animator anim = other.GetComponent<Animator>();

        if (anim != null)
            anim.SetInteger("ani", 0);

        focus_On_Crystal();

        if (puzzleManager != null)
            puzzleManager.StartGame();
        else
            Debug.LogError("PuzzleManager is not assigned!");
    }

    // Called when the puzzle is completed.
    public void TransformPlayer()
    {
        if (normalPlayer == null || swordPlayer == null)
        {
            Debug.LogError("Player references are missing!");
            return;
        }

        // Deactivate the normal player.
        normalPlayer.SetActive(false);

        // Activate the sword player at its own predefined position.
        swordPlayer.SetActive(true);

        // Update the gameplay camera target.
        if (gameplay_cam != null)
            gameplay_cam.Target.TrackingTarget = swordPlayer.transform;

        // Return to gameplay.
        focus_On_Gameplay();

        Debug.Log("Crystal Sword unlocked!");
    }
}
