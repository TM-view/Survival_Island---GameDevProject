using UnityEngine;
[CreateAssetMenu(fileName = "New Shoot Action", menuName = "Items/Actions/Shoot")]
public class ShootAction : ItemAction
{
    public override void Execute(ItemHolder holder, Vector3 targetPos)
    {
        holder.PlayShootAnimation();
    }
}
