using System.Collections;
using UnityEngine;

public class BossIntro : MonoBehaviour
{
    public BossAI boss;
    public CanvasGroup titleGroup;
    public GameObject[] hideDuringIntro;   // drag BossHealthBar and BossName here

    public float fadeTime = 1f;
    public float holdTime = 1.5f;
    public float firstDelay = 0.5f;
    public float runDuration = 2f;

    void Start()
    {
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        // Freeze the hero
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        MoveSword move = p != null ? p.GetComponent<MoveSword>() : null;

        if (move != null)
        {
            move.enabled = false;
            Rigidbody2D rb = p.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
            Animator a = p.GetComponent<Animator>();
            if (a != null) a.SetInteger("anima", 0);
        }

        foreach (GameObject g in hideDuringIntro)
            if (g != null) g.SetActive(false);

        yield return new WaitForSeconds(firstDelay);

        // Fade the title in, hold, fade out
        yield return Fade(0f, 1f);
        yield return new WaitForSeconds(holdTime);
        yield return Fade(1f, 0f);

        // Start the fight
        foreach (GameObject g in hideDuringIntro)
            if (g != null) g.SetActive(true);

        // Start the boss fight.
        if (boss != null)
            boss.StartFight();

        // Run the hero automatically after the intro.
        if (move != null)
        {
            yield return StartCoroutine(AutomaticRun(move));
        }
    }

    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            if (titleGroup != null)
                titleGroup.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        if (titleGroup != null) titleGroup.alpha = to;
    }
    IEnumerator AutomaticRun(MoveSword move)
    {
        Rigidbody2D rb = move.GetComponent<Rigidbody2D>();
        Animator anim = move.GetComponent<Animator>();

        // Disable player input during automatic running.
        move.enabled = false;

        // Face right.
        Vector3 scale = move.transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        move.transform.localScale = scale;

        // Running animation.
        if (anim != null)
            anim.SetInteger("anima", 3);

        // Move right.
        if (rb != null)
            rb.linearVelocity = new Vector2(move.moveSpeed, rb.linearVelocity.y);

        yield return new WaitForSeconds(runDuration);

        // Stop horizontal movement.
        if (rb != null)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        // Return to idle.
        if (anim != null)
            anim.SetInteger("anima", 0);

        // Restore player control.
        move.enabled = true;
    }
}