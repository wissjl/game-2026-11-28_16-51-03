using UnityEngine;
using System.Collections.Generic;

public class SwordHitbox : MonoBehaviour
{
    public int damage = 1;

    private HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();
    private HashSet<BossHealth> hitBosses = new HashSet<BossHealth>();

    private Collider2D col;
    private bool wasColliderOn;

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        // Clear the lists each time a new swing starts (collider switches on)
        if (col != null && col.enabled && !wasColliderOn)
        {
            hitEnemies.Clear();
            hitBosses.Clear();
        }
        wasColliderOn = col != null && col.enabled;
    }

    private void OnTriggerEnter2D(Collider2D other) { TryHit(other); }
    private void OnTriggerStay2D(Collider2D other)  { TryHit(other); }

    private void TryHit(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null && !hitEnemies.Contains(enemy))
        {
            hitEnemies.Add(enemy);
            enemy.TakeDamage(damage);
        }

        BossHealth boss = other.GetComponentInParent<BossHealth>();
        if (boss != null && !hitBosses.Contains(boss))
        {
            hitBosses.Add(boss);
            boss.TakeDamage(damage);
        }
    }
}