using UnityEngine;

[CreateAssetMenu(fileName = "New Eat Action", menuName = "Items/Actions/Eat")]
public class EatAction : ItemAction
{
    public float damage = 10f;
    public float range = 1.5f;

    public override void Execute(ItemHolder holder, Vector3 targetPos)
    {
        holder.PlayEatAnimation();
        Collider2D hit = Physics2D.OverlapCircle(targetPos, range);
        if (hit != null)
        {
            Debug.Log("ตีโดน: " + hit.name + " ดาเมจ: " + damage);
        }
    }
}