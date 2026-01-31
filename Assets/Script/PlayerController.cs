using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Ground Check Settings")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Sprite Settings")]
    public Sprite idleSprite;
    public Sprite jumpSprite;
    private SpriteRenderer myRenderer;

    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        myRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        Flip();
        HandleSpriteAnimation();
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    void Flip()
    {
        if ((isFacingRight && horizontalInput < 0) || (!isFacingRight && horizontalInput > 0))
        {
            isFacingRight = !isFacingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
    private void OnDrawGizmos()
    {
        if(groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    void HandleSpriteAnimation()
    {
        if (myRenderer == null) return;

        // เช็คว่ายืนอยู่บนพื้นไหม (isGrounded คือตัวแปรที่คุณใช้อยู่เดิม)
        // ถ้าคุณใช้ชื่ออื่น เช่น isGround หรือ grounded ให้แก้ชื่อตรงนี้ให้ตรงกันนะครับ
        if (isGrounded)
        {
            // ถ้าอยู่บนพื้น -> ใช้รูปยืน
            myRenderer.sprite = idleSprite;
        }
        else
        {
            // ถ้าลอยอยู่กลางอากาศ -> ใช้รูปกระโดด
            myRenderer.sprite = jumpSprite;
        }
    }
}
