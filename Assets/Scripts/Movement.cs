using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    [Header("MOVEMENT")]
    public float moveSpeed = 5f;
    public float runSpeed = 9f;
    [Range(0f, 1f)]
    public float movementSmoothing = 0.1f;

    [Header("JUMP")]
    public float jumpForce = 12f;
    public bool canDoubleJump = true;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    [Header("DASH")]
    public bool canDash = true;
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f;

    [Tooltip("Jumlah maksimal dash sebelum harus menyentuh tanah lagi")]
    public int maxDashCount = 2;

    [Header("GROUND CHECK")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("REFERENSI KOMPONEN")]
    public SpriteRenderer spriteRenderer;
    public Animator animator;


    private Rigidbody2D rb;
    private bool isGrounded;
    private bool hasDoubleJumped;
    private bool isDashing;
    private int dashesRemaining;
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector2 smoothVelocity = Vector2.zero;
    private bool isFacingRight = true;

    private Vector2 moveInput;
    private bool jumpHeld;
    private bool runHeld;

    private bool jumpBuffered = false;
    private float jumpBufferTime = 0.15f;
    private float jumpBufferCounter = 0f;

    private bool dashBuffered = false;

    private static readonly int AnimSpeed = Animator.StringToHash("Speed");
    private static readonly int AnimGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int AnimJumping = Animator.StringToHash("IsJumping");
    private static readonly int AnimDashing = Animator.StringToHash("IsDashing");

    // UNITY METHODS 

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;

        dashesRemaining = maxDashCount;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null)
            animator = GetComponent<Animator>();

        if (groundCheck == null)
        {
            GameObject go = new GameObject("GroundCheck");
            go.transform.SetParent(transform);
            go.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheck = go.transform;
        }
    }

    private void Update()
    {
        // Jump buffer countdown
        if (jumpBuffered)
        {
            jumpBufferCounter -= Time.deltaTime;
            if (jumpBufferCounter <= 0f)
                jumpBuffered = false;
        }

        // Dash cooldown
        if (dashesRemaining < maxDashCount)
        {
            dashCooldownTimer -= Time.deltaTime;
            if (dashCooldownTimer <= 0f && isGrounded)
            {
                dashesRemaining = maxDashCount; 
            }
        }
    }

    private void FixedUpdate()
    {
        CheckGround();

        if (isDashing)
        {
            HandleDash();
            return;
        }

        HandleMovement();
        HandleJump();
        HandleDashTrigger();
        ApplyBetterJump();
    }

    // INPUT CALLBACKS 

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpBuffered = true;
            jumpBufferCounter = jumpBufferTime;
        }
        jumpHeld = value.isPressed;
    }

    public void OnSprint(InputValue value)
    {
        runHeld = value.isPressed;
    }

    public void OnDash(InputValue value)
    {
        if (value.isPressed)
            dashBuffered = true;
    }

    // MOVEMENT 

    private void HandleMovement()
    {
        float speed = runHeld ? runSpeed : moveSpeed;
        Vector2 target = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
        rb.linearVelocity = Vector2.SmoothDamp(rb.linearVelocity, target, ref smoothVelocity, movementSmoothing);

        if (moveInput.x > 0 && !isFacingRight) Flip();
        else if (moveInput.x < 0 && isFacingRight) Flip();

        if (animator != null)
            animator.SetFloat(AnimSpeed, Mathf.Abs(rb.linearVelocity.x));
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        if (spriteRenderer != null)
            spriteRenderer.flipX = !isFacingRight;
        else
        {
            Vector3 s = transform.localScale;
            s.x *= -1;
            transform.localScale = s;
        }
    }

    // JUMP 

    private void HandleJump()
    {
        if (!jumpBuffered) return;

        if (isGrounded)
        {
            Jump();
            hasDoubleJumped = false;
            jumpBuffered = false;
        }
        else if (canDoubleJump && !hasDoubleJumped)
        {
            Jump();
            hasDoubleJumped = true;
            jumpBuffered = false;
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void ApplyBetterJump()
    {
        if (rb.linearVelocity.y < 0)
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        else if (rb.linearVelocity.y > 0 && !jumpHeld)
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
    }

    // DASH 

    private void HandleDashTrigger()
    {
        if (!dashBuffered) return;
        dashBuffered = false;

        if (!canDash) return;
        if (dashesRemaining <= 0) return;

        StartDash();
    }

    private void StartDash()
    {
        isDashing = true;
        dashesRemaining--;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    private void HandleDash()
    {
        dashTimer -= Time.fixedDeltaTime;
        float dir = isFacingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(dir * dashSpeed, 0f);

        if (dashTimer <= 0f)
        {
            isDashing = false;
            rb.gravityScale = 3f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.5f, 0f);
        }
    }

    // GROUND CHECK 

    private void CheckGround()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (!wasGrounded && isGrounded)
        {
            hasDoubleJumped = false;
            dashesRemaining = maxDashCount; 
        }
    }
    
}