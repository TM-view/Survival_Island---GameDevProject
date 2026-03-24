using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemDrop : MonoBehaviour
{
    [Header("Data")]
    public ItemObject itemObject; // ข้อมูลจาก ScriptableObject
    public int amount = 1;        // จำนวนที่ดรอป (เช่น กองไม้ 5 ชิ้น)

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        ApplyItemData();
    }

    // ฟังก์ชันสำหรับตั้งค่าไอเทม (ใช้ตอนเสกไอเทมออกมาจากศัตรูหรือกล่อง)
    public void SetItem(ItemObject newItem, int newAmount)
    {
        itemObject = newItem;
        amount = newAmount;
        ApplyItemData();
    }

    private void ApplyItemData()
    {
        if (itemObject != null)
        {
            // ดึงรูป Icon จาก SO มาแสดงผลในโลก
            sr.sprite = itemObject.itemSprite;
        }
    }

    public void DropItemToGround(Vector3 ItemDropPos, ItemObject itemObj, int Amount)
    {
        ItemDrop drop = Instantiate(
                        gameObject,
                        ItemDropPos,
                        Quaternion.identity
                    ).GetComponent<ItemDrop>();
        
        drop.itemObject = itemObj;
        drop.amount = Amount;
    }
}