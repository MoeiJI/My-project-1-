using UnityEngine;

public class ItemWater : MonoBehaviour
{
    [Header("Item Settings")]
    public string playerTag = "Player"; // ค่าเริ่มต้นคือ Tag ชื่อ Player

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // แก้ไขจาก Player (ที่ไม่มีเครื่องหมายคำพูด) เป็น playerTag (ชื่อตัวแปรที่เราตั้งไว้)
        if (collision.CompareTag(playerTag))
        {
            // สั่งให้ไอเทมทำลายตัวเอง (หายไปจากฉาก)
            Destroy(gameObject);

            // แสดงข้อความใน Console เพื่อยืนยันว่าเก็บได้แล้ว
            Debug.Log("เก็บน้ำ (ItemWater) สำเร็จ!");
        }
    }
}