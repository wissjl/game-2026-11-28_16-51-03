using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    public Color activeColor = new Color(0.6f, 1f, 0.6f, 1f);
    private bool activated;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player")) return;
        activated = true;

        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.SetCheckpoint(transform.position);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = activeColor;

        Debug.Log("Checkpoint saved");
    }
}