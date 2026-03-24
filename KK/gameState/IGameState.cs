using UnityEngine;
public interface IGameState
{
    void OnEnter();                     // ทำงานครั้งแรกตอนเปลี่ยนเข้าสถานะนี้
    void OnUpdate();                    // ทำงานทุกเฟรม (คล้าย Update ใน MonoBehaviour)
    void OnExit();                      // ทำงานตอนกำลังจะเปลี่ยนไปสถานะอื่น
    void OnUseItemPressed(Vector2 mousePosition);            // ทำงานเมื่อผู้เล่นกดปุ่มใช้ไอเทม
    void OnInventoryTogglePressed();    // ทำงานเมื่อผู้เล่นกดปุ่มเปิด/ปิด Inventory
    void OnSelectSlot(int slotIndex);   // ทำงานเมื่อผู้เล่นกดปุ่มเลือก Quick Slot
    void OnScroll(float scrollValue);  // ทำงานเมื่อผู้เล่นใช้ Scroll Wheel
    void OnSkillAPressed();
    void OnSkillBPressed();
}