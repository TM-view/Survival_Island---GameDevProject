using UnityEngine;
using System.Collections;


public class GameplayState : IGameState
{
    public void OnEnter()
    {
        Object.FindFirstObjectByType<QuickSlotDisplay>()?.RefreshHighlights();
    }
    public void OnUpdate(){}
    public void OnExit() { }

    public void OnInventoryTogglePressed()
    {
        InventoryManager.Instance.ToggleInventory(true);
        GameStateMachine.Instance.ChangeState(new InventoryState());
    }

    public void OnSelectSlot(int slotIndex)
    {
        InventoryManager.Instance.SetCurrentSlotIndex(slotIndex);
    }

    public void OnUseItemPressed(Vector2 mousePosition)
    {
        // 1. หาตำแหน่ง World Point
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 10f));
        worldPos.z = 0;

        // 2. สั่งผ่าน ItemHolder โดยตรง (ไม่ต้องเช็ค Logic เยอะที่นี่)
        // เพราะ ItemHolder จะเช็คเองว่ากำลัง Animate อยู่ไหม หรือมีของไหม
        ItemHolder holder = Object.FindFirstObjectByType<ItemHolder>();
        if (holder != null)
        {
            holder.UseItem(worldPos);
        }
    }



    public void OnScroll(float scrollValue)
    {
        
        InventoryManager.Instance.ScrollQuickSlot(scrollValue);
    }

    public void OnSkillAPressed()
    {
        Debug.Log("A");
        // มองหา PerkManager ในซีน (เพราะโหลดมาทีหลังจึงต้องหาใหม่หรือดักไว้)
        Object.FindAnyObjectByType<PerkManager>()?.TryUseActive(0);
    }

    public void OnSkillBPressed()
    {
        Debug.Log("B");
        Object.FindAnyObjectByType<PerkManager>()?.TryUseActive(1);
    }

}