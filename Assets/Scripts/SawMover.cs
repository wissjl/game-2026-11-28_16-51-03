using UnityEngine;

public class SawMover : MonoBehaviour
{
    [Header("Patrol")]
    public float distance = 4f;   // total length of the path
    public float speed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // The saw patrols from (start - distance/2) to (start + distance/2)
        float offset = Mathf.PingPong(Time.time * speed, distance) - distance / 2f;
        transform.position = startPos + new Vector3(offset, 0f, 0f);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? startPos : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(center + Vector3.left * distance / 2f,
                        center + Vector3.right * distance / 2f);
    }
}