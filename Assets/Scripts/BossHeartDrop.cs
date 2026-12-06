using UnityEngine;

[RequireComponent(typeof(BossHealth))]
public class BossHeartDrop : MonoBehaviour
{
    public GameObject heartPrefab;   // your Heart pickup prefab from Level 1
    public float dropY = -3f;        // floor height where the heart appears
    public float minX = -6f;
    public float maxX = 6f;
    public float dropScale = 1f;     // raise it if the heart looks tiny

    private BossHealth health;

    void Awake()
    {
        health = GetComponent<BossHealth>();
    }

    void OnEnable()  { health.OnPhaseChanged += Drop; }
    void OnDisable() { health.OnPhaseChanged -= Drop; }

    void Drop(int phase)
    {
        if (heartPrefab == null) return;

        float x = Random.Range(minX, maxX);
        GameObject go = Instantiate(heartPrefab, new Vector3(x, dropY, 0f), Quaternion.identity);
        go.transform.localScale *= dropScale;
    }
}