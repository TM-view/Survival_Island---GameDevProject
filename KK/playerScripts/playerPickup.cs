using UnityEngine;

public class playerPickup : MonoBehaviour
{
    [Header("Settings")]
    public float pickupRange = 1.0f;

    private CircleCollider2D playerPickupCollider;

    void Start()
    {
        // ตั้งค่า Collider ให้เป็นวงกลมตามระยะที่กำหนด
        playerPickupCollider = GetComponent<CircleCollider2D>();
        playerPickupCollider.isTrigger = true;
        playerPickupCollider.radius = pickupRange;
    }

    void OnTriggerEnter2D(Collider2D target)
    {
        // 1. เช็คว่าสิ่งที่ชนคือไอเทมดรอปหรือไม่ (ต้องตั้ง Tag: ItemDrop)
        if (!target.CompareTag("ItemDrop")) return;

        // 2. ดึงสคริปต์ ItemDrop ออกมาเพื่อเอาข้อมูลไอเทมและจำนวน
        ItemDrop droppedItem = target.GetComponent<ItemDrop>();

        if (droppedItem != null && droppedItem.itemObject != null)
        {
            // 3. ส่งข้อมูลไปให้ InventoryManager (ผ่าน Singleton)
            // ส่งทั้งตัวไอเทม และ จำนวน (amount)
            int leftover = InventoryManager.Instance.AddItem(
                droppedItem.itemObject,
                droppedItem.amount
            );

            // 4. ถ้าเก็บสำเร็จ (กระเป๋าไม่เต็ม) ให้ทำลายไอเทมที่พื้นทิ้ง
            if (leftover <= 0)
            {
                // เก็บหมด → ลบทิ้ง
                Destroy(target.gameObject);
                // Debug.Log($"เก็บ {droppedItem.itemObject.name} x{droppedItem.amount} หมดแล้ว");
            }
            else
            {
                // เก็บได้บางส่วน
                droppedItem.amount = leftover;
                // Debug.Log($"เก็บบางส่วน เหลือ {leftover}");
            }
        }
    }

    // วาดวงกลมสีเหลืองในหน้า Scene เพื่อให้เห็นระยะเก็บของ
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}