using UnityEngine;
[CreateAssetMenu(fileName = "New Cast Action", menuName = "Items/Actions/Cast")]
public class CastAction : ItemAction
{
    public override void Execute(ItemHolder holder, Vector3 targetPos)
    {
        holder.PlayCastAnimation();
    }
}
