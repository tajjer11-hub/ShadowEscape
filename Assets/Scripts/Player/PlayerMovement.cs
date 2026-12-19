using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;

    [HideInInspector] public bool controlEnabled = true;

    private Animator animator;
    private Rigidbody2D rb;
    private Vector3 baseScale = Vector3.one;
    private float horizontalInput;
    private bool jumpHeld;
    private bool jumpRequested;
    private bool jumpReleased;
    private bool isGrounded;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float stunUntil;
    private MovingPlatform platform;

    private const float CoyoteTime = 0.1f;
    private const float JumpBufferTime = 0.12f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        baseScale = new Vector3(Mathf.Abs(transform.localScale.x), Mathf.Abs(transform.localScale.y), 1f);
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        horizontalInput = 0f;
        if (controlEnabled && Keyboard.current != null)
        {
            Keyboard k = Keyboard.current;
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) horizontalInput = -1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) horizontalInput = 1f;

            bool jumpKey = k.spaceKey.isPressed || k.wKey.isPressed || k.upArrowKey.isPressed;
            bool jumpDown = k.spaceKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame;
            if (jumpDown) jumpBufferTimer = JumpBufferTime;
            if (jumpHeld && !jumpKey) jumpReleased = true;
            jumpHeld = jumpKey;
        }

        // Ground check (also finds the moving platform we stand on)
        Collider2D ground = null;
        if (groundCheck != null)
            ground = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        isGrounded = ground != null;
        platform = ground != null ? ground.GetComponentInParent<MovingPlatform>() : null;

        coyoteTimer = isGrounded ? CoyoteTime : coyoteTimer - Time.deltaTime;
        jumpBufferTimer -= Time.deltaTime;

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            jumpRequested = true;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
            animator.SetFloat("VerticalSpeed", rb.velocity.y);
        }

        if (horizontalInput > 0f) transform.localScale = new Vector3(baseScale.x, baseScale.y, 1f);
        else if (horizontalInput < 0f) transform.localScale = new Vector3(-baseScale.x, baseScale.y, 1f);
    }

    private void FixedUpdate()
    {
        Vector2 v = rb.velocity;

        if (Time.time >= stunUntil)
        {
            v.x = horizontalInput * moveSpeed;
            if (platform != null) v.x += platform.Velocity.x;
        }

        if (jumpRequested)
        {
            v.y = jumpForce;
            AudioManager.Play("jump", 0.8f);
            FX.Burst(groundCheck != null ? groundCheck.position : transform.position, new Color(0.8f, 0.8f, 0.9f, 0.8f), 6, 1.5f, 0.1f, 0.35f, 0f);
        }
        else if (jumpReleased && v.y > 0f)
        {
            v.y *= 0.5f; // short hop when the key is released early
        }

        jumpRequested = false;
        jumpReleased = false;
        rb.velocity = v;
    }

    public void Stun(float seconds)
    {
        stunUntil = Time.time + seconds;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
