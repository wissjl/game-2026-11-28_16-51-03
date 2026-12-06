using System;
using System.Collections;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 20;

    [Header("Phases (percent of health left)")]
    [Range(0f, 1f)] public float phase2Threshold = 0.6f;
    [Range(0f, 1f)] public float phase3Threshold = 0.3f;

    [Header("Hit flash")]
    public Color flashColor = new Color(1f, 0.4f, 0.4f, 1f);
    public float flashDuration = 0.1f;

    public event Action<int, int> OnHealthChanged; // current, max
    public event Action<int> OnPhaseChanged;       // new phase number
    public event Action OnDied;

    public int CurrentHealth { get; private set; }
    public int Phase { get; private set; } = 1;
    public bool IsDead { get; private set; }
    public bool IsInvulnerable { get; set; }

    private SpriteRenderer sr;
    private Color baseColor = Color.white;
    private Coroutine flashRoutine;

    void Awake()
    {
        CurrentHealth = maxHealth;
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) baseColor = sr.color;
    }

    public void SetBaseColor(Color c)
    {
        baseColor = c;
        if (sr != null) sr.color = c;
    }

    public void TakeDamage(int amount = 1)
    {
        if (IsDead || IsInvulnerable) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        Debug.Log("Boss health: " + CurrentHealth + "/" + maxHealth);

        if (CurrentHealth <= 0)
        {
            IsDead = true;
            if (sr != null) sr.color = baseColor;
            OnDied?.Invoke();
            Debug.Log("Boss defeated");
            return;
        }

        UpdatePhase();

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    void UpdatePhase()
    {
        float ratio = (float)CurrentHealth / maxHealth;
        int newPhase = 1;
        if (ratio <= phase3Threshold) newPhase = 3;
        else if (ratio <= phase2Threshold) newPhase = 2;

        if (newPhase != Phase)
        {
            Phase = newPhase;
            OnPhaseChanged?.Invoke(Phase);
            Debug.Log("Boss phase: " + Phase);
        }
    }

    IEnumerator FlashRoutine()
    {
        if (sr == null) yield break;
        sr.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        sr.color = baseColor;
    }

    [ContextMenu("Test Damage")]
    void TestDamage()
    {
        TakeDamage(1);
    }
}