using UnityEngine;

[CreateAssetMenu(fileName = "ItemAction", menuName = "Item/Actions")]
public abstract class ItemAction : ScriptableObject
{
    public bool aim360;
    public abstract void Execute(ItemHolder holder, Vector3 targetPos);
}