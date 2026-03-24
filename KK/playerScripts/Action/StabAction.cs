using UnityEngine;

[CreateAssetMenu(fileName = "New Stab Action", menuName = "Items/Actions/Stab")]
public class StabAction : ItemAction
{
    public float damage = 10f;
    public float range = 1.5f;

    public override void Execute(ItemHolder holder, Vector3 targetPos)
    {
        holder.PlayStabAnimation();
        Collider2D hit = Physics2D.OverlapCircle(targetPos, range);
        if (hit != null)
        {
            Debug.Log("ตีโดน: " + hit.name + " ดาเมจ: " + damage);
        }
    }
}