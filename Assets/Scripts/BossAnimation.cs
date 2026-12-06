using UnityEngine;

[RequireComponent(typeof(BossHealth))]
public class BossAnimation : MonoBehaviour
{
    public Animator anim;

    [Header("Phase colors")]
    public Color phase1Color = Color.white;
    public Color phase2Color = new Color(1f, 0.85f, 0.75f, 1f);
    public Color phase3Color = new Color(1f, 0.55f, 0.55f, 1f);

    private BossHealth health;

    void Awake()
    {
        health = GetComponent<BossHealth>();
        if (anim == null) anim = GetComponent<Animator>();
    }

    void OnEnable()
    {
        health.OnPhaseChanged += HandlePhase;
        health.OnDied += HandleDeath;
    }

    void OnDisable()
    {
        health.OnPhaseChanged -= HandlePhase;
        health.OnDied -= HandleDeath;
    }

    void HandlePhase(int phase)
    {
        anim.SetTrigger("Hurt");
        health.SetBaseColor(phase == 3 ? phase3Color : phase == 2 ? phase2Color : phase1Color);
    }

    void HandleDeath()
    {
        anim.SetTrigger("Die");

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }

    public void PlayFire()
    {
        anim.SetTrigger("Fire");
    }

    public void SetFlying(bool value)
    {
        anim.SetBool("Flying", value);
    }

    [ContextMenu("Test Fire")]
    void TestFire()
    {
        PlayFire();
    }
}