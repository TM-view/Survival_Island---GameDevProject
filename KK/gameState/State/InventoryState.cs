using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class InventoryState : IGameState
{
    public void OnEnter() 
    {
        Object.FindFirstObjectByType<QuickSlotDisplay>()?.RefreshHighlights();
    }

    public void OnUpdate()
    {
        
    }

    public void OnExit() 
    {

    }
    public void OnUseItemPressed(Vector2 mousePosition)
    {
        // 1. เช็คสดๆ ว่าตอนนี้เม้าส์ทับ UI อะไรอยู่ไหม (รวมถึงพวก Slot ต่างๆ ด้วย)
        if (IsPointerOverUIElement())
        {
            // ถ้าทับ UI แปลว่าผู้เล่นอาจจะกำลังกดใส่ของ, ย้ายของ หรือคลิกปุ่ม
            // เราต้อง return ออกไปเลย เพื่อปล่อยให้ SlotUI ทำงานของมัน
            return; 
        }

        // 2. ถ้าไม่ได้ทับ UI เลย (คลิกพื้นที่ว่างในโลกของเกม) ถึงจะสั่ง Drop ของ
        if (!InventoryManager.Instance.GetGrabbedSlot().IsEmpty)
        {
            Debug.Log("Clicked on empty space: Dropping item...");
            InventoryManager.Instance.InventoryDropItem();
        }
    }

    public void OnInventoryTogglePressed()
    {
        InventoryManager.Instance.ToggleInventory(false);
        InventoryManager.Instance.ReturnGrabbedItemToInventory();
        GameStateMachine.Instance.ChangeState(new GameplayState());
    }

    public void OnSelectSlot(int slotIndex)
    {
        // Debug.Log("You cant change slot while in inventory");
    }

    public void OnScroll(float scrollValue)
    {
        // Debug.Log("You cant scroll while in inventory");
    }

    // ฟังก์ชัน Helper สำหรับเช็ค UI แบบแม่นยำ (ใส่ไว้ในคลาสนี้หรือทำเป็น Static Utility ก็ได้)
    private bool IsPointerOverUIElement()
    {
        var eventData = new PointerEventData(EventSystem.current);
        eventData.position = Mouse.current.position.ReadValue();
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
    }

    public void OnSkillAPressed(){ }

    public void OnSkillBPressed(){ }
}