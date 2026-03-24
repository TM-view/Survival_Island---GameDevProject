using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class SettingState : IGameState
{
    public void OnEnter()
    {   
        Debug.Log("In setting");
        MenuUIManager.Instance.ShowSetting(true);
    }

    public void OnUpdate() { }

    public void OnExit()
    {
        Debug.Log("Out setting");
        MenuUIManager.Instance.ShowSetting(false);
    }

    public void OnUseItemPressed(Vector2 mousePosition) { }
    public void OnInventoryTogglePressed() { }
    public void OnSelectSlot(int slotIndex) { }
    public void OnScroll(float scrollValue) { }
    public void OnSkillAPressed(){ }
    public void OnSkillBPressed(){ }
}
