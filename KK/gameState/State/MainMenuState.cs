using UnityEngine;

public class MainMenuState : IGameState
{
    public void OnEnter()
    {
        MenuUIManager.Instance.ShowMainMenu(true);
        // ปลดล็อกเมาส์ให้กดเมนูได้ (ถ้าเกมเดิมล็อกเมาส์ไว้)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnUpdate() { }

    public void OnExit()
    {
        Debug.Log("Out Menu State");
        // ปิดหน้า Main Menu เมื่อจะย้ายไป State อื่น
        MenuUIManager.Instance.ShowMainMenu(false);
    }

    // ฟังก์ชันเหล่านี้ปล่อยว่างไว้ เพราะในหน้าเมนูเราไม่ได้ใช้ระบบ Inventory/Item
    public void OnUseItemPressed(Vector2 mousePosition) { }
    public void OnInventoryTogglePressed() { }
    public void OnSelectSlot(int slotIndex) { }
    public void OnScroll(float scrollValue) { }
    public void OnSkillAPressed(){ }
    public void OnSkillBPressed(){ }
}