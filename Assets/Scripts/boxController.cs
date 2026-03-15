using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BoxController : MonoBehaviour
{
    public float maxSpeed = 3f;      // ความเร็วสูงสุดที่กล่องวิ่งได้
    public float stopThreshold = 0.05f; // ค่าที่ใช้ตัดให้หยุดสนิท

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        // จำกัดความเร็วแกน X
        float clampedX = Mathf.Clamp(rb.linearVelocity.x, -maxSpeed, maxSpeed);
        rb.linearVelocity = new Vector2(clampedX, rb.linearVelocity.y);

        // ถ้าความเร็วต่ำมาก ให้หยุดสนิท (กันไหล)
        if (Mathf.Abs(rb.linearVelocity.x) < stopThreshold)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }
}