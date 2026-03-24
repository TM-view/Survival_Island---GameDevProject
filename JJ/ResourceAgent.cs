using System.Linq;
using UnityEngine;

public class ResourceAgent : MonoBehaviour, IDamageable
{
    public HitType[] hitType;
    EnemyStats stats;
    public float minDamage; 


    void Awake()
    {
        stats = GetComponent<EnemyStats>();
    }

    public void TakeDamage(DamageInfo info)
    {

        if (hitType.Contains(HitType.melee) || hitType.Contains(HitType.ranged) || hitType.Contains(HitType.magic))
        {
            stats.TakeDamage(info.damageAmount);
        }
        else if (hitType.Contains(HitType.axePower))
        {
            stats.TakeDamage(info.axeDamage);
        }
        else if (hitType.Contains(HitType.pickaxePower))
        {
            if (info.pickaxeDamage >= minDamage) stats.TakeDamage(info.pickaxeDamage);
        }
    }
}