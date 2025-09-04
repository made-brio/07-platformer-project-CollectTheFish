using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float deathYThreshold;
    public Vector3 spawnPosition;
    public float moveSpeed = 10;
    public float jumpForce = 5f;
    public Animator playerAnimator;
    public SpriteRenderer PlayerSprite;
    public float minX = -10f;
    public float maxX = 10f;

    private bool isGrounded = false;
    private float horizontalInput;
    private Rigidbody2D rb;
    private Vector3 originalScale; // <-- simpan scale awal

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPosition = transform.position;
        originalScale = transform.localScale; // simpan scale awal
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if ((Input.GetKeyDown(KeyCode.Space) ||
             Input.GetKeyDown(KeyCode.W) ||
             Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            AudioManager.Instance.PlayJumpSFX();
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);

        playerAnimator.SetBool("RUN", Mathf.Abs(horizontalInput) > 0);
        playerAnimator.SetBool("JUMP", !isGrounded);

        // Flip entire transform safely using originalScale
        if (horizontalInput < 0)
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        else if (horizontalInput > 0)
            transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}
