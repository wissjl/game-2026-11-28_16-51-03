using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    // Also checked while standing inside, so the player gets hurt again
    // once the invincibility time ends.
    void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    void TryDamage(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (PlayerHealth.Instance == null) return;

        PlayerHealth.Instance.TakeDamage(damage);
    }
}