using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class UpgradeState : IGameState
{
    public void OnEnter()
    {   
        Debug.Log("In Upgrade");
        MenuUIManager.Instance.ShowUpgrade(true);
    }

    public void OnUpdate() { }

    public void OnExit()
    {
        Debug.Log("Out Upgrade");
        MenuUIManager.Instance.ShowUpgrade(false);
    }

    public void OnUseItemPressed(Vector2 mousePosition) { }
    public void OnInventoryTogglePressed() { }
    public void OnSelectSlot(int slotIndex) { }
    public void OnScroll(float scrollValue) { }
    public void OnSkillAPressed(){ }
    public void OnSkillBPressed(){ }
}
