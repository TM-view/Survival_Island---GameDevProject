using UnityEngine;
using System.Collections;


public class RelicBuildState : IGameState
{
    public void OnEnter()
    {   
        Debug.Log("In Relic State");
        MenuUIManager.Instance.ShowCharacterMockup(true);
    }

    public void OnUpdate() { }
    public void OnExit()
    {
        Debug.Log("Out Relic State");
        MenuUIManager.Instance.ShowCharacterMockup(false);
    }


    // Implement interface methods (ปล่อยว่าง)
    public void OnUseItemPressed(Vector2 mousePosition) { }
    public void OnInventoryTogglePressed() { }
    public void OnSelectSlot(int slotIndex) { }
    public void OnScroll(float scrollValue) { }
    public void OnSkillAPressed(){ }
    public void OnSkillBPressed(){ }
}
