using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PitZone : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (PlayerHealth.Instance == null) return;

        PlayerHealth.Instance.TakeDamage(damage, true);

        // If the player just died, Game Over handles it (Part 6)
        if (PlayerHealth.Instance.IsDead) return;

        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.RespawnPlayer();
    }
}