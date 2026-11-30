using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    [Header("Item")]
    public ItemType type;
    public int amount = 1;

    [Header("Feedback")]
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float soundVolume = 0.8f;
    public GameObject pickupEffect;   // particle prefab (optional)

    [Header("Floating animation")]
    public float bobHeight = 0.12f;
    public float bobSpeed = 2f;

    private Vector3 startPos;
    private float timeOffset;
    private bool collected;

    void Start()
    {
        startPos = transform.position;
        timeOffset = Random.Range(0f, 6.28f); // so items don't all bob in sync
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * bobSpeed + timeOffset) * bobHeight;
        transform.position = startPos + new Vector3(0f, y, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;

        if (Inventory.Instance != null)
            Inventory.Instance.Add(type, amount);
        else
            Debug.LogWarning("No Inventory in the scene!");

        if (pickupSound)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);

        if (pickupEffect)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}