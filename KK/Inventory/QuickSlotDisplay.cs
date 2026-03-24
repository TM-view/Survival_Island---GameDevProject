using UnityEngine;

public class QuickSlotDisplay : InventoryDisplay
{
    protected override void Start()
    {
        targetData = InventoryManager.Instance.playerInventory;
        startIndex = 0;
        numberOfSlots = InventoryManager.Instance.quickSlotCount; // ใช้ค่าจาก InventoryManager เพื่อกำหนดจำนวนช่องใน Quick Slot
        // เรียก SetupUI ใน Start ของ InventoryDisplay เพื่อสร้าง UI
        base.Start();
        
        if(InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnCurrentSlotIndexChanged += (index) => RefreshHighlights();
        }
        RefreshHighlights(); // เริ่มต้นด้วยการอัพเดต Highlight ตาม currentSlotIndex
    }

    public override void RefreshHighlights()
    {
        if (GameStateMachine.Instance == null || InventoryManager.Instance == null) return;

        // เช็คเงื่อนไขแค่ "ครั้งเดียว" ก่อนวน Loop (Performance ดีกว่า)
        bool isGameplay = GameStateMachine.Instance.CurrentState is GameplayState;
        int currentIdx = InventoryManager.Instance.currentSlotIndex;

        foreach (var slot in uiSlots)
        {
            // ตัดสินใจ: ต้องเป็น Gameplay State และ Index ตรงกันเท่านั้น
            bool shouldHighlight = isGameplay && (slot.slotIndex == currentIdx);
            slot.SetSelected(shouldHighlight);
        }
    }

    private void HandleCurrentSlotIndexChanged(int selectedIndex)
    {
        RefreshHighlights();
    }

    public override void SetDisplayActive(bool isActive)
    {
        base.SetDisplayActive(isActive);
        if(isActive) RefreshHighlights();
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        // ถอดการจอง Event เพื่อป้องกัน Error
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnCurrentSlotIndexChanged -= HandleCurrentSlotIndexChanged;
        }
    }


}