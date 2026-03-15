using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    private float length, startPos;
    public GameObject cam;         // ต้องลาก Main Camera มาใส่ในช่องนี้ที่ Inspector
    public float parallaxEffect;   // ค่าความหน่วง (เช่น 0.2, 0.5, 0.8) ยิ่งเลขเยอะยิ่งขยับช้า

    void Start()
    {
        // 1. บันทึกตำแหน่ง X เริ่มต้น "ที่วางไว้ในหน้า Scene"
        // บรรทัดนี้สำคัญมาก เพราะจะทำให้ภาพเริ่มขยับจากที่ที่คุณวางไว้ ไม่ใช่วิ่งไปหาจุด 0
        startPos = transform.position.x;

        // 2. วัดความกว้างของรูปภาพเพื่อใช้ในการวนลูป (Infinite Scrolling)
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // ใช้ LateUpdate เพื่อให้พื้นหลังขยับ "หลังจาก" กล้องขยับเสร็จแล้ว จะช่วยลดอาการภาพสั่น
    void LateUpdate()
    {
        if (cam == null) return; // ป้องกัน Error หากลืมลากกล้องใส่

        // 3. คำนวณระยะทางที่พื้นหลังต้องขยับจริง
        // (ตำแหน่งกล้อง * ค่าความหน่วง)
        float distance = (cam.transform.position.x * parallaxEffect);

        // 4. คำนวณระยะสำหรับเช็คว่ากล้องเดินพ้นขอบรูปหรือยัง
        float temp = (cam.transform.position.x * (1 - parallaxEffect));

        // 5. อัปเดตตำแหน่งภาพ: จุดที่วางไว้ตอนแรก (startPos) + ระยะที่เลื่อนตามกล้อง (distance)
        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);

        // 6. ระบบวนลูปภาพ (Infinite Scrolling) 
        // เมื่อเดินไปจนเกือบสุดรูป ให้ย้ายตำแหน่งอ้างอิงไปข้างหน้าหรือข้างหลัง

        /*if (temp > startPos + length)
        {
            startPos += length;
        }
        else if (temp < startPos - length)
        {
            startPos -= length;
        }
        */
    }
}