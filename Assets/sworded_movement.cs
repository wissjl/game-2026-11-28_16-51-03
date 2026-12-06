
using UnityEngine;
using System.Collections;

public class MoveSword : MonoBehaviour
{
    [Header("Movement")]
    public Animator anim;
    public Rigidbody2D rb;
    public float moveSpeed = 16f;
    public float jumpForce = 15f;

    [Header("Ground Check")]
    public Transform groundcheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;
    public float peakThreshold = 0.1f;

    [Header("Sword Attack")]
    public BoxCollider2D attackHitbox;
    public float attackDuration = 0.7f;
    public float hitboxStartDelay = 0.2f;
    public float hitboxActiveDuration = 0.2f;
    public float attackCooldown = 0.8f;

    private float horizontalInput;
    private bool isGrounded;
    private bool wasAirborne;
    private bool hasStartedFalling;
    private bool isLanding;
    private bool landingStarted;
    private bool isAttacking;

    private float nextAttackTime;

    private const int Idle = 0;
    private const int Land = 1;
    private const int Jump = 2;
    private const int Walk = 3;
    private const int Hurt = 4;
    private const int Attack_an = 5;
    private Vector3 originalScale;

    void Awake()
    {
        if (anim == null)
            anim = GetComponent<Animator>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (attackHitbox != null)
            attackHitbox.enabled = false;
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Read movement input
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Ground detection
        isGrounded = Physics2D.OverlapCircle(
            groundcheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Start sword attack
        if (Input.GetKeyDown(KeyCode.Space) &&
            isGrounded &&
            !isAttacking &&
            !isLanding &&
            Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            StartCoroutine(Attack());
        }

        // Do not change animations while attacking
        if (isAttacking)
            return;

        // Grounded animations
        if (isGrounded && rb.linearVelocity.y <= 0.01f)
        {
            hasStartedFalling = false;

            if (wasAirborne && !landingStarted)
            {
                wasAirborne = false;
                landingStarted = true;
                isLanding = true;

                anim.SetInteger("anima", Land);
            }
            else if (isLanding)
            {
                AnimatorStateInfo stateInfo =
                    anim.GetCurrentAnimatorStateInfo(0);

                if (stateInfo.IsName("grounded_sword") &&
                    stateInfo.normalizedTime >= 1f &&
                    !anim.IsInTransition(0))
                {
                    isLanding = false;
                    landingStarted = false;

                    anim.SetInteger(
                        "anima",
                        horizontalInput != 0f ? Walk : Idle
                    );
                }
            }
            else
            {
                anim.SetInteger(
                    "anima",
                    horizontalInput != 0f ? Walk : Idle
                );
            }
        }
        else
        {
            wasAirborne = true;

            if (rb.linearVelocity.y > peakThreshold)
            {
                anim.SetInteger("anima", Jump);
            }
            else if (!hasStartedFalling &&
                     Mathf.Abs(rb.linearVelocity.y) <= peakThreshold)
            {
                anim.SetInteger("anima", Jump);
            }
            else
            {
                hasStartedFalling = true;
                anim.SetInteger("anima", Jump);
            }
        }

        // Jump
        if (Input.GetKeyDown(KeyCode.UpArrow) &&
            isGrounded &&
            !isLanding)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            wasAirborne = true;
            hasStartedFalling = false;
            isLanding = false;
            landingStarted = false;

            anim.SetInteger("anima", Jump);
        }

        // Flip player
        if (horizontalInput > 0)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(originalScale.x),
                originalScale.y,
                originalScale.z
            );
        }
        else if (horizontalInput < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(originalScale.x),
                originalScale.y,
                originalScale.z
            );
        };
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(
                isAttacking ? 0f : horizontalInput * moveSpeed,
                rb.linearVelocity.y
            );
        }
    }

    private IEnumerator Attack()
    {
        isAttacking = true;

        anim.SetInteger("anima", Attack_an);

        // Wait until the sword reaches the enemy
        yield return new WaitForSeconds(hitboxStartDelay);

        if (attackHitbox != null)
            attackHitbox.enabled = true;

        // Hitbox active window
        yield return new WaitForSeconds(hitboxActiveDuration);

        if (attackHitbox != null)
            attackHitbox.enabled = false;

        // Wait for the remaining animation time
        float remainingTime = Mathf.Max(
            0f,
            attackDuration - hitboxStartDelay - hitboxActiveDuration
        );

        yield return new WaitForSeconds(remainingTime);

        isAttacking = false;
    }

    private void OnDisable()
    {
        if (attackHitbox != null)
            attackHitbox.enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundcheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                groundcheck.position,
                groundCheckRadius
            );
        }
    }
    
}
