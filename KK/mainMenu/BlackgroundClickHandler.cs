using UnityEngine;
using UnityEngine.EventSystems;

public class BackgroundClickHandler : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if(GameStateMachine.Instance.CurrentState is GameplayState || GameStateMachine.Instance.CurrentState is MainMenuState) return;
        if(GameStateMachine.Instance.CurrentState is InventoryState)
        {
            GameStateMachine.Instance.ChangeState(new GameplayState());
        }else
        {
            GameStateMachine.Instance.ChangeState(new MainMenuState());
        }
    }
}