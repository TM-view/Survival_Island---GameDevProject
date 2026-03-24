using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlotUI : SlotUI, IPointerClickHandler
{
    public ArmorType acceptedArmorType;
    public bool isAccessory; // ถ้าเป็น Accessory ให้ติ๊กช่องนี้ใน Inspector
    public AudioClip EquipSound;

    public virtual void OnPointerClick(PointerEventData eventData)
    {
    InventorySlot grabbed = InventoryManager.Instance.GetGrabbedSlot();

    // ขั้นที่ 2: เช็คไอเทมในมือ
    if (grabbed == null) {
        return;
    }
    
    if (grabbed.IsEmpty) {
        Debug.Log("<color=yellow>[Step 2]</color> Hand is empty. Trying to unequip...");
    } else {
        Debug.Log($"<color=yellow>[Step 2]</color> Hand has: {grabbed.item.name}");
    }

    // ขั้นที่ 3: เช็คเงื่อนไข ArmorType
    if (!grabbed.IsEmpty)
        {
            if (isAccessory)
            {
                // ถ้าช่องนี้เป็น Accessory แต่ของในมือไม่ใช่ AccessoryObject -> วางไม่ได้
                if (!(grabbed.item is AccessoryObject))
                {
                    Debug.LogWarning("<color=red>[Step 3 Fail]</color> Item is not an Accessory!");
                    return;
                }
            }
            else 
            {
                // ถ้าช่องนี้เป็นเกราะปกติ (Armor)
                if (grabbed.item is ArmorObject armor)
                {
                    Debug.Log($"<color=white>Comparing: Item({armor.armorType}) vs Slot({acceptedArmorType})</color>");
                    if (armor.armorType != acceptedArmorType)
                    {
                        Debug.LogWarning("<color=red>[Step 3 Fail]</color> ArmorType Mismatch!");
                        return; 
                    }
                }
                else
                {
                    Debug.LogWarning("<color=red>[Step 3 Fail]</color> Item is not Armor!");
                    return;
                }
            }
        }

    AudioManager.Instance.PlaySFX(EquipSound);
    
    // ขั้นที่ 4: เช็คการเรียก Manager
    Debug.Log("<color=green>[Step 4]</color> Conditions passed! Calling SwapItem...");
    EquipmentManager.Instance.SwapItem(acceptedArmorType, grabbed, isAccessory);

    // ขั้นที่ 5: เช็คการอัปเดต UI
    UpdateSlotUINoText(EquipmentManager.Instance.GetSlotData(acceptedArmorType, isAccessory));
    InventoryManager.Instance.NotifyGrabbedItemChanged();
    Debug.Log("<color=white>[Step 5]</color> UI Updated.");

    }
}