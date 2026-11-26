using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpSpeed = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private static readonly int Jump = Animator.StringToHash("isJumping");
    private static readonly int Moving = Animator.StringToHash("isMoving");

    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private Animator animator;
    private float moveInput;
    private bool jumpPressed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        jumpPressed |= Input.GetButtonDown("Jump") ||
            Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

        if (moveInput != 0f)
            sprite.flipX = moveInput < 0f;

        animator.SetBool(Moving, moveInput != 0f && Mathf.Abs(body.linearVelocity.x) > 0.05f);
        animator.SetBool(Jump, !IsGrounded());
    }

    private void FixedUpdate()
    {
        float verticalSpeed = body.linearVelocity.y;
        if (jumpPressed && IsGrounded())
            verticalSpeed = jumpSpeed;

        jumpPressed = false;
        body.linearVelocity = new Vector2(moveInput * speed, verticalSpeed);
    }

    private bool IsGrounded()
    {
        return body.linearVelocity.y <= 0.05f && groundCheck &&
            Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }
}
