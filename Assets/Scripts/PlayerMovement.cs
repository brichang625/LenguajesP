using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpSpeed = 7f;
    [SerializeField] private Sprite walkFrameOne;
    [SerializeField] private Sprite walkFrameTwo;

    private const float WalkFrameDuration = 0.125f;

    private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private Sprite idleSprite;
    private float walkTime;
    private float moveInput;
    private bool jumpPressed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        idleSprite = sprite.sprite;
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        jumpPressed |= Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

        if (moveInput != 0f)
            sprite.flipX = moveInput < 0f;

        UpdateWalkPose(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        float verticalSpeed = body.linearVelocity.y;
        if (jumpPressed && IsGrounded())
            verticalSpeed = jumpSpeed;

        jumpPressed = false;
        body.linearVelocity = new Vector2(moveInput * speed, verticalSpeed);
    }

    private void UpdateWalkPose(float deltaTime)
    {
        Vector2 velocity = body.linearVelocity;
        bool walking = moveInput != 0f && Mathf.Abs(velocity.x) > 0.05f &&
            velocity.y <= 0.05f && IsGrounded();
        if (!walking || !walkFrameOne || !walkFrameTwo)
        {
            walkTime = 0f;
            sprite.sprite = idleSprite;
            return;
        }

        sprite.sprite = walkTime < WalkFrameDuration ? walkFrameOne : walkFrameTwo;
        walkTime = Mathf.Repeat(walkTime + deltaTime, 2f * WalkFrameDuration);
    }

    private bool IsGrounded()
    {
        int count = body.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
                return true;
        }

        return false;
    }
}
