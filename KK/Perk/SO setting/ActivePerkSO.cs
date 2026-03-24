using UnityEngine;

public abstract class ActivePerkSO : BasePerkSO 
{
    [Header("Skill A (Primary) Settings")]
    public float skillADamage;
    public float skillACooldown;
    public float skillAManaCost;

    [Header("Skill B (Secondary) Settings")]
    public float skillBDamage;
    public float skillBCooldown;
    public float skillBManaCost;

    // ลูกๆ ต้องเขียน Logic การทำงานเองโดยระบุ index (0 หรือ 1)
    public abstract void Execute(GameObject user, Vector2 direction, int skillIndex);
}