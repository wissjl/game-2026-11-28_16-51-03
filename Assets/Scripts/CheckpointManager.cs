using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    public Transform player;
    private Vector3 respawnPoint;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player != null) respawnPoint = player.position;
    }

    public void SetCheckpoint(Vector3 position)
    {
        respawnPoint = position;
    }

    public void RespawnPlayer()
    {
        if (player == null) return;

        player.position = respawnPoint;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }
}