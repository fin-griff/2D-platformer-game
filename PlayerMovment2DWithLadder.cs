using System.Numerics;
using UnityEngine;

public class PlayerMovment2DWithLadder : MonoBehaviour
{
    [Header("Movment setting")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Ladder Settings")]
    public float climbSpeed = 3f;

    private Rigidbody2D rb;
    private float moveInput;
    private float verticalInput;
    private bool isGrounded;
    private bool isOnLadder;
    private bool isClimbing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
    }
    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // Handles jumping
        if (Input.GetButtonDown("jump") && isGrounded && !isClimbing)
        {
          rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForcw);  
        }

        // Handles ladder climbing
        if (isOnLadder && MathF.Abs(VerticalInput) > 0f)
        {
            isClimbing = true;
        }

        // Exit ladder when not holding vertical input
        if (!isOnLadder)
        {
            isClimbing = false;
        }
     }

    void FixedUpdate()
     {
        // Horizontal movement
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // Climbing movement
        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, verticalInput * climbSpeed);
        }
        else
        {
            rb.gravityScale = 1f;
        }
     }

     void oncollisionEnter2D(Collision2D collision)
     {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
     }
     
void oncollisionExit2D(Collision2D collision)
     {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
     }
     void OnTriggerEnter2D(Collider2D other)
     {
        if (other.gameObject.CompareTag("Ladder"))
        {
            isOnLadder = true;
        }
     }
     void OnTriggerExit2D(Collider2D other)
     {
        if (other.CompareTag("Ladder"))
        {
            isOnLadder = false;
        }
     }
}