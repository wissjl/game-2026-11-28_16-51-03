using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("0 = moves with the world, 1 = stays fixed on screen")]
    [Range(0f, 1f)] public float parallaxX = 0.1f;
    [Range(0f, 1f)] public float parallaxY = 0f;

    private Transform cam;
    private Vector3 startPos;
    private Vector3 camStartPos;

    void Start()
    {
        cam = Camera.main.transform;
        startPos = transform.position;
        camStartPos = cam.position;
    }

    void LateUpdate()
    {
        Vector3 camMove = cam.position - camStartPos;
        transform.position = new Vector3(
            startPos.x + camMove.x * parallaxX,
            startPos.y + camMove.y * parallaxY,
            startPos.z);
    }
}