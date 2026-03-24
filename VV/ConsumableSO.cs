using UnityEngine;

[CreateAssetMenu(fileName = "ConsumableSO", menuName = "Resource/Consumable")]
public class ConsumableSO : ItemObject
{
    public int unitPerUse = 1;
    
    public float healthRestore;
    public float manaRestore;
    public float hungerRestore;
    
    //regen (overTime) healthRestore x healthRegenTime (1sec)
    public int healthRegenTime = 1;  
    public int manaRegenTime = 1;
}
