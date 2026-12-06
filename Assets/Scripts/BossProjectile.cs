using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BossProjectile : MonoBehaviour
{
    public int damage = 1;
    public float lifetime = 5f;
    public bool destroyOnGround = true;

    private Vector2 velocity;

    public void Launch(Vector2 direction, float speed)
    {
        velocity = direction.normalized * speed;
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += (Vector3)(velocity * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerHealth.Instance != null)
                PlayerHealth.Instance.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (destroyOnGround && other.gameObject.layer == LayerMask.NameToLayer("ground"))
            Destroy(gameObject);
    }
}