using UnityEngine;

public abstract class CombatEntityStatsSO : BaseEntityStatsSO
{
    [Header("Combat Stats")]
    public float baseStrength = 5f;
    public float bonusKnockback = 2f;
    public float baseAttackSpeed = 1f;

    [Header("Movement")]
    public float baseMovementSpeed = 5f;
}