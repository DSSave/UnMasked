using UnityEngine;

public class FallReset : MonoBehaviour
{
    [Header("Target")]
    public Transform respawnPoint; // จุดที่จะให้ผู้เล่นไปเกิดใหม่

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ตรวจสอบว่าเป็น Player ไหม (อย่าลืมตั้ง Tag Player ที่ตัวผู้เล่น)
        if (collision.CompareTag("Player"))
        {
            // 1. ย้ายตำแหน่ง
            collision.transform.position = respawnPoint.position;

            // 2. รีเซ็ตความเร็ว (ไม่งั้นจะร่วงต่อด้วยความเร็วเดิม)
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
    }
}