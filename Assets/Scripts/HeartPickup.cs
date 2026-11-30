using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HeartPickup : MonoBehaviour
{
    [Header("Healing")]
    public int healAmount = 1;

    [Header("Feedback")]
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float soundVolume = 1f;
    public GameObject pickupEffect;

    [Header("Floating animation")]
    public float bobHeight = 0.12f;
    public float bobSpeed = 2f;

    private Vector3 startPos;
    private float timeOffset;

    void Start()
    {
        startPos = transform.position;
        timeOffset = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * bobSpeed + timeOffset) * bobHeight;
        transform.position = startPos + new Vector3(0f, y, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = PlayerHealth.Instance;
        if (health == null || health.IsDead) return;

        // Already at full health: leave the heart for later
        if (health.CurrentHealth >= health.maxHealth) return;

        health.Heal(healAmount);

        if (pickupSound)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);

        if (pickupEffect)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}