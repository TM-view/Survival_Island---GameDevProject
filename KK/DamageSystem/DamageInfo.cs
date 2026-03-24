using UnityEngine;

public enum HitType
{
    melee,
    ranged,
    magic,
    axePower,
    pickaxePower
}

public struct DamageInfo
{
    public float damageAmount;
    public float pickaxeDamage;
    public float axeDamage;

    public float knockbackForce;
    public float hitDuration;

    public Vector2 hitDirection;

    public HitType hitType;

    public GameObject attacker;
}

public interface IDamageable
{
    void TakeDamage(DamageInfo info);
}