using UnityEngine;
using Unity.Cinemachine;

public class camera : MonoBehaviour
{
    public CinemachineCamera gameplay_cam;
    public CinemachineCamera forge_cam;
    public CinemachineCamera crystal_camera;
    public DynamicHammerSlider hammeringGame;
    public Move playerMovement;
    private bool triggered = false;

    public void focus_On_Cheminée()
    {
        crystal_camera.Priority = 0;
        gameplay_cam.Priority = 0;
        forge_cam.Priority = 1;
    }
    
    public void focus_On_Gameplay()
    {
        crystal_camera.Priority = 0;
        gameplay_cam.Priority = 1;
        forge_cam.Priority = 0;
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;

            playerMovement = other.GetComponent<Move>();

            if (playerMovement != null)
            {
                

                // Stop the player's physics movement too.
                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

                if (rb != null)
                    rb.linearVelocity = Vector2.zero;

                // Stop the player's animation.
                Animator anim = other.GetComponent<Animator>();
                if (anim != null)
                    anim.SetInteger("ani", 0);
                playerMovement.enabled = false;
                    
            }

            focus_On_Cheminée();

            hammeringGame.StartGame();
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player")){
            focus_On_Gameplay();
        }
    }
    public void EnablePlayerMovement()
    {
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }
    }
}
