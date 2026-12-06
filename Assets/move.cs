using UnityEngine;
using System.Collections;

public class Move : MonoBehaviour
{
    public Animator anim;
    public Rigidbody2D rb;

    public float moveSpeed = 16f;
    public float jumpForce = 15f;

    public Transform groundcheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    public float peakThreshold = 0.1f;

    private float horizontalInput;
    private bool isGrounded;
    private bool wasAirborne;
    private bool hasStartedFalling;
    private bool isLanding;

    private const int Idle = 0;
    private const int Walk = 1;
    private const int Jump = 2;
    private const int AirMax = 3;
    private const int Fall = 3;
    private const int Land = 5;

    public bool playIntro = true;
    public float introRunDuration = 2f;
    private bool isIntroRunning;

    void Awake()
    {
        if (anim == null)
            anim = GetComponent<Animator>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        if (playIntro){
            StartCoroutine(IntroRun());
        }
        
        
    }

    void Update()
    {
        if (isIntroRunning)
        {
            return;
        }
        // Read horizontal input.
        horizontalInput = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
            horizontalInput = -1f;
        else if (Input.GetKey(KeyCode.RightArrow))
            horizontalInput = 1f;

        // Check whether the character is touching the ground.
        isGrounded = Physics2D.OverlapCircle(
            groundcheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Choose the animation based on whether the hero is grounded or airborne.
        if (isGrounded && rb.linearVelocity.y <= 0.01f)
        {
            hasStartedFalling = false;

            if (wasAirborne)
            {
                isLanding = true;
                anim.SetInteger("ani", Land);
                wasAirborne = false;
            }
            else if (isLanding)
            {
                AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

                if (stateInfo.IsName("fall_grounded") &&
                    stateInfo.normalizedTime >= 1f &&
                    !anim.IsInTransition(0))
                {
                    isLanding = false;
                    anim.SetInteger("ani", horizontalInput != 0f ? Walk : Idle);
                }
                else
                {
                    anim.SetInteger("ani", Land);
                }
            }
            else
            {
                anim.SetInteger("ani", horizontalInput != 0f ? Walk : Idle);
            }
        }
        else
        {
            wasAirborne = true;

            if (rb.linearVelocity.y > peakThreshold)
            {
                anim.SetInteger("ani", Jump);
            }
            else if (!hasStartedFalling &&
                     Mathf.Abs(rb.linearVelocity.y) <= peakThreshold)
            {
                anim.SetInteger("ani", AirMax);
            }
            else
            {
                hasStartedFalling = true;
                anim.SetInteger("ani", Fall);
            }
        }

        // Jump once per landing.
        if (Input.GetKeyDown(KeyCode.UpArrow) &&
            isGrounded &&
            rb.linearVelocity.y <= 0.01f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            wasAirborne = true;
            hasStartedFalling = false;
            isLanding = false;
            anim.SetInteger("ani", Jump);
        }

        // Face the direction of movement.
        if (horizontalInput != 0f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(horizontalInput);
            transform.localScale = scale;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void OnDrawGizmosSelected()
    {
        if (groundcheck == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundcheck.position, groundCheckRadius);
    }
    IEnumerator IntroRun()
    {
        isIntroRunning = true;

        // Face right.
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        transform.localScale = scale;

        // Play walking/running animation.
        anim.SetInteger("ani", Walk);

        // Automatically move right.
        horizontalInput = 1f;

        yield return new WaitForSeconds(introRunDuration);

        // Stop automatic movement.
        isIntroRunning = false;
        horizontalInput = 0f;

        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );

        // Return to idle.
        anim.SetInteger("ani", Idle);

        Debug.Log("Intro finished. Player control enabled!");
    }
}