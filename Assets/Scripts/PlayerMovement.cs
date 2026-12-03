using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpSpeed = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;

    private static readonly int Jump = Animator.StringToHash("isJumping");
    private static readonly int Moving = Animator.StringToHash("isMoving");

    private static readonly int Sliding = Animator.StringToHash("isSliding");
    private static readonly int FacingBack = Animator.StringToHash("isFacingBack");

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
        bool grounded = IsGrounded();
        animator.SetBool(Jump, !grounded);
        bool downHeld = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool groundedPose = grounded && !jumpPressed && downHeld;
        animator.SetBool(FacingBack, groundedPose && moveInput == 0f);
        animator.SetBool(Sliding, groundedPose && moveInput != 0f &&
            Mathf.Abs(body.linearVelocity.x) > 0.05f);
    }

    private void FixedUpdate()
    {
        float verticalSpeed = body.linearVelocity.y;
        if (jumpPressed && IsGrounded())
        {
            verticalSpeed = jumpSpeed;
            if (audioSource && jumpSound)
                audioSource.PlayOneShot(jumpSound);
        }

        jumpPressed = false;
        body.linearVelocity = new Vector2(moveInput * speed, verticalSpeed);
    }

    private bool IsGrounded()
    {
        return body.linearVelocity.y <= 0.05f && groundCheck &&
            Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }
}
