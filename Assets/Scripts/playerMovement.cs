using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 8f;
    public float sprintSpeed = 14f;
    public float acceleration = 50f;
    public float deceleration = 40f;
    public float jumpForce = 12f;

    [Header("Physics Settings")]
    public float gravityScale = 3f;

    [Header("Health System")]
    public int maxHealth = 1;
    private int currentHealth;
    public string gameOverSceneName = "GameOver";

    [Header("Audio Settings")]
    public AudioSource footstepSource;
    public AudioClip footstepClip;
    public float footstepDelay = 0.4f;
    private float footstepTimer;

    [Header("Sprint System (3s Use / 4s CD)")]
    public float sprintDuration = 3f;
    public float cooldownTime = 4f;

    private float currentSpeed;
    private float sprintTimer;
    private float cooldownTimer;
    private bool isSprinting;
    private bool canSprint = true;

    private Rigidbody2D rb;
    private float moveInput;
    [SerializeField] private bool isGrounded;
    private bool facingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        currentSpeed = walkSpeed;
        rb.gravityScale = gravityScale;
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (rb.gravityScale != gravityScale) rb.gravityScale = gravityScale;

        moveInput = Input.GetAxis("Horizontal");

        if (moveInput > 0 && !facingRight) Flip();
        else if (moveInput < 0 && facingRight) Flip();

        HandleSprint();
        HandleFootsteps(); // ระบบเสียงที่แก้ไขใหม่

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    // --- ส่วนของเสียงเดินที่แก้ไขให้หยุดทันที ---
    void HandleFootsteps()
    {
        // เงื่อนไข: ถ้ากดเดิน และ อยู่บนพื้น
        if (Mathf.Abs(moveInput) > 0.1f && isGrounded)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0)
            {
                if (footstepSource != null && footstepClip != null)
                {
                    // เล่นเสียง 1 ครั้ง
                    footstepSource.PlayOneShot(footstepClip);
                }

                float currentDelay = isSprinting ? footstepDelay * 0.6f : footstepDelay;
                footstepTimer = currentDelay;
            }
        }
        else
        {
            // ถ้าหยุดเดิน หรือตัวลอยอยู่ ให้สั่งหยุดเสียงทันที
            if (footstepSource != null && footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
            // รีเซ็ต Timer เป็น 0 เพื่อให้กดเดินปุ๊บ เสียงก้าวแรกดังทันที ไม่ต้องรอ
            footstepTimer = 0;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        SceneManager.LoadScene(gameOverSceneName);
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    void HandleSprint()
    {
        if (Input.GetKey(KeyCode.LeftShift) && Mathf.Abs(moveInput) > 0.1f && canSprint)
        {
            isSprinting = true;
            currentSpeed = sprintSpeed;
            sprintTimer += Time.deltaTime;
            if (sprintTimer >= sprintDuration) ApplyCooldown();
        }
        else
        {
            isSprinting = false;
            currentSpeed = walkSpeed;
        }
        if (!canSprint)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0) canSprint = true;
        }
    }

    void ApplyCooldown()
    {
        canSprint = false;
        isSprinting = false;
        currentSpeed = walkSpeed;
        sprintTimer = 0;
        cooldownTimer = cooldownTime;
    }

    void FixedUpdate()
    {
        float targetSpeed = moveInput * currentSpeed;
        float speedDif = targetSpeed - rb.linearVelocity.x;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        rb.AddForce(speedDif * accelRate * Vector2.right);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Box"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f) isGrounded = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("thorn")) TakeDamage(1);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Box"))
        {
            isGrounded = false;
        }
    }
}