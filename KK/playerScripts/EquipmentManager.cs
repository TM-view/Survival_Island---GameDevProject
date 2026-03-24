using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance { get; private set; }

    // เก็บ Slot โดยใช้ ArmorType เป็น Key
    public Dictionary<ArmorType, InventorySlot> equipmentSlots = new Dictionary<ArmorType, InventorySlot>();
    public InventorySlot accessorySlot = new InventorySlot();

    // Event แจ้งเตือนเมื่อมีการเปลี่ยนแปลงไอเทม
    public event Action<ArmorType, InventorySlot> OnEquipmentUpdated;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Initialize slots ตาม ArmorType (Head, Chest, Legs)
        foreach (ArmorType type in Enum.GetValues(typeof(ArmorType)))
        {
            equipmentSlots[type] = new InventorySlot();
        }
    }

    public void SwapItem(ArmorType type, InventorySlot handSlot, bool isAccessory)
    {
        InventorySlot targetSlot = isAccessory ? accessorySlot : equipmentSlots[type];

        // Logic การสลับของ
        ItemObject tempItem = targetSlot.item;
        int tempAmount = targetSlot.amount;

        targetSlot.item = handSlot.item;
        targetSlot.amount = handSlot.amount;

        handSlot.item = tempItem;
        handSlot.amount = tempAmount;

        // แจ้งระบบอื่น (เช่น PlayerStatsHandler) ว่าข้อมูลเปลี่ยนแล้ว
        OnEquipmentUpdated?.Invoke(type, targetSlot);

    }

    // ฟังก์ชันสำหรับส่งค่าพลังป้องกันรวมจากชุดเกราะทั้งหมดออกไป
    public float GetTotalEquipmentDefense()
    {
        float totalBonus = 0;

        // รวมพลังป้องกันจากเกราะทุกชิ้น
        foreach (var slot in equipmentSlots.Values)
        {
            if (slot.item != null && slot.item is ArmorObject armor)
            {
                totalBonus += armor.defense; 
            }
        }

        return totalBonus;
    }

    public float GetTotalAccessorySpeed()
    {
        if (accessorySlot.item != null && accessorySlot.item is AccessoryObject acc)
        {
            return acc.bonusMovementSpeed;
        }
        return 0;
    }

    public InventorySlot GetSlotData(ArmorType type, bool isAccessory)
    {
        return isAccessory ? accessorySlot : equipmentSlots[type];
    }

    public AccessoryObject GetEquippedAccessory()
    {
        if (accessorySlot.item != null && accessorySlot.item is AccessoryObject acc)
        {
            return acc;
        }
        return null;
    }
}