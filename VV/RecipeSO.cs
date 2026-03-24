using UnityEngine;

[CreateAssetMenu(fileName = "RecipeSO", menuName = "Resource/CraftRecipe")]
public class RecipeSO : ScriptableObject
{
    public ItemObject[] craftingMaterial;
    public int[] requiredAmount;
    public ItemObject result;
    public int resultAmount = 1;
    public bool needCraftingTable = false;
    public bool needFurnace = false;
    public bool needEnchantingTable = false;
}
