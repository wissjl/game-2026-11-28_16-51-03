using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BossHealth))]
public class BossAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform mouthPoint;
    public GameObject fireballPrefab;
    public GameObject shockwavePrefab;

    [Header("Arena (world coordinates)")]
    public float hoverY = 0f;       // height while flying
    public float slamY = -3f;       // height of the dragon when it lands
    public float shockwaveY = -3f;  // height where shockwaves travel
    public float minX = -8f;
    public float maxX = 8f;

    [Header("Movement")]
    public float keepDistance = 4f;
    public float bobHeight = 0.25f;
    public float bobSpeed = 2f;
    public float startDelay = 2f;

    [Header("Fireball")]
    public float fireWindUp = 0.6f;

    [Header("Dive slam")]
    public float diveWindUp = 0.8f;
    public float diveSpeed = 22f;
    public float groundedTime = 0.5f;
    public float shockwaveSpeed = 7f;

    [Header("Per phase (Phase 1, 2, 3)")]
    public float[] moveSpeed = { 3f, 4f, 5.5f };
    public float[] attackPause = { 2.2f, 1.6f, 1.1f };
    public int[] fireballCount = { 1, 2, 3 };
    public float[] fireballSpeed = { 7f, 9f, 11f };
    public float[] diveChance = { 0.3f, 0.4f, 0.5f };

    private BossHealth health;
    private BossAnimation bossAnim;
    private bool isDiving;
    private bool lastWasDive;

    int P { get { return Mathf.Clamp(health.Phase, 1, 3) - 1; } }

    void Awake()
    {
        health = GetComponent<BossHealth>();
        bossAnim = GetComponent<BossAnimation>();
    }

    void OnEnable()  { health.OnDied += HandleDeath; }
    void OnDisable() { health.OnDied -= HandleDeath; }

    public bool waitForIntro = false;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        transform.position = new Vector3(transform.position.x, hoverY, transform.position.z);
        if (bossAnim != null) bossAnim.SetFlying(true);

        if (!waitForIntro) StartFight();
    }

    public void StartFight()
    {
        StartCoroutine(Brain());
    }

    IEnumerator Brain()
    {
        yield return new WaitForSeconds(startDelay);

        while (!health.IsDead)
        {
            yield return Chase(attackPause[P]);

            bool dive = Random.value < diveChance[P] && !lastWasDive;
            lastWasDive = dive;

            if (dive) yield return DiveAttack();
            else      yield return FireballAttack();
        }
    }

    // ---------- Movement ----------

    IEnumerator Chase(float duration)
    {
        float t = 0f;
        while (t < duration && !health.IsDead)
        {
            float side = transform.position.x >= player.position.x ? 1f : -1f;
            float tx = Mathf.Clamp(player.position.x + side * keepDistance, minX, maxX);
            float ty = hoverY + Mathf.Sin(Time.time * bobSpeed) * bobHeight;

            Vector3 target = new Vector3(tx, ty, transform.position.z);
            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed[P] * Time.deltaTime);

            FacePlayer();
            t += Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator MoveTo(Vector2 target, float speed)
    {
        Vector3 t = new Vector3(target.x, target.y, transform.position.z);
        while (Vector3.Distance(transform.position, t) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, t, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = t;
    }

    void FacePlayer()
    {
        // The dragon sprite looks LEFT by default
        float sign = player.position.x > transform.position.x ? -1f : 1f;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * sign;
        transform.localScale = s;
    }

    // ---------- Attack 1: fireballs ----------

    IEnumerator FireballAttack()
    {
        int count = fireballCount[P];
        for (int i = 0; i < count && !health.IsDead; i++)
        {
            FacePlayer();
            if (bossAnim != null) bossAnim.PlayFire();
            yield return new WaitForSeconds(fireWindUp);

            if (health.IsDead) yield break;
            Shoot();
            yield return new WaitForSeconds(0.35f);
        }
    }

    void Shoot()
    {
        if (fireballPrefab == null) return;

        Vector3 origin = mouthPoint != null ? mouthPoint.position : transform.position;
        Vector2 dir = player.position - origin;

        GameObject go = Instantiate(fireballPrefab, origin, Quaternion.identity);
        BossProjectile proj = go.GetComponent<BossProjectile>();
        if (proj != null) proj.Launch(dir, fireballSpeed[P]);
    }

    // ---------- Attack 2: dive slam + shockwaves ----------

    IEnumerator DiveAttack()
    {
        // 1. Fly above the hero's current position
        float x = Mathf.Clamp(player.position.x, minX, maxX);
        yield return MoveTo(new Vector2(x, hoverY + 1f), moveSpeed[P] * 2f);

        // 2. Warning: shake in place (the position is already locked)
        Vector3 basePos = transform.position;
        float t = 0f;
        while (t < diveWindUp && !health.IsDead)
        {
            transform.position = basePos + new Vector3(Random.Range(-0.12f, 0.12f), 0f, 0f);
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = basePos;
        if (health.IsDead) yield break;

        // 3. Dive
        isDiving = true;
        yield return MoveTo(new Vector2(basePos.x, slamY), diveSpeed);
        isDiving = false;

        // 4. Impact: shockwaves from phase 2
        if (health.Phase >= 2) SpawnShockwaves();

        if (bossAnim != null) bossAnim.SetFlying(false);

        // 5. Vulnerable on the ground
        yield return new WaitForSeconds(groundedTime);

        if (bossAnim != null) bossAnim.SetFlying(true);

        // 6. Fly back up
        yield return MoveTo(new Vector2(transform.position.x, hoverY), moveSpeed[P] * 2f);
    }

    void SpawnShockwaves()
    {
        if (shockwavePrefab == null) return;

        for (int dir = -1; dir <= 1; dir += 2)
        {
            Vector3 pos = new Vector3(transform.position.x + dir * 1.5f, shockwaveY, transform.position.z);
            GameObject go = Instantiate(shockwavePrefab, pos, Quaternion.identity);
            BossProjectile proj = go.GetComponent<BossProjectile>();
            if (proj != null) proj.Launch(new Vector2(dir, 0f), shockwaveSpeed);
        }
    }

    // The dragon hurts the hero only while diving
    void OnTriggerStay2D(Collider2D other)
    {
        if (!isDiving || !other.CompareTag("Player")) return;
        if (PlayerHealth.Instance != null) PlayerHealth.Instance.TakeDamage(1);
    }

    // ---------- Death ----------

    void HandleDeath()
    {
        StopAllCoroutines();
        if (bossAnim != null) bossAnim.SetFlying(false);
        isDiving = false;

        foreach (BossProjectile p in FindObjectsByType<BossProjectile>(FindObjectsSortMode.None))
            Destroy(p.gameObject);

        StartCoroutine(FallToGround());
    }

    IEnumerator FallToGround()
    {
        yield return MoveTo(new Vector2(transform.position.x, slamY), 8f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(minX, hoverY, 0), new Vector3(maxX, hoverY, 0));
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(minX, slamY, 0), new Vector3(maxX, slamY, 0));
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(minX, shockwaveY, 0), new Vector3(maxX, shockwaveY, 0));
    }
}