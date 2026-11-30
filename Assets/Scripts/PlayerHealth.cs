using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    [Header("Health")]
    public int maxHealth = 3;

    [Header("Invincibility after a hit")]
    public float invincibleTime = 1f;
    public float flashInterval = 0.1f;

    public event Action<int, int> OnHealthChanged; // current, max
    public event Action OnDied;

    public int CurrentHealth { get; private set; }
    public bool IsInvincible { get; private set; }
    public bool IsDead { get; private set; }

    private SpriteRenderer[] renderers;

    void Awake()
    {
        Instance = this;
        CurrentHealth = maxHealth;
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void Start()
    {
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount = 1, bool ignoreInvincibility = false)
{
    if (IsDead) return;
    if (IsInvincible && !ignoreInvincibility) return;

    CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
    OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    Debug.Log("Health: " + CurrentHealth + "/" + maxHealth);

    if (CurrentHealth <= 0)
    {
        IsDead = true;
        OnDied?.Invoke();
        Debug.Log("Player died");
        return;
    }

    StopAllCoroutines();
    StartCoroutine(InvincibleRoutine());
}

    public void Heal(int amount = 1)
    {
        if (IsDead) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ResetHealth()
    {
        StopAllCoroutines();
        SetVisible(true);
        IsInvincible = false;
        IsDead = false;
        CurrentHealth = maxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    IEnumerator InvincibleRoutine()
    {
        IsInvincible = true;
        float timer = 0f;
        bool visible = true;

        while (timer < invincibleTime)
        {
            visible = !visible;
            SetVisible(visible);
            yield return new WaitForSeconds(flashInterval);
            timer += flashInterval;
        }

        SetVisible(true);
        IsInvincible = false;
    }

    void SetVisible(bool value)
    {
        foreach (var r in renderers)
            if (r != null) r.enabled = value;
    }

    [ContextMenu("Test Damage")]
    void TestDamage()
    {
        TakeDamage(1);
    }
}