using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerStats", menuName = "Stats/PlayerStats")]
public class PlayerStatsSO : CombatEntityStatsSO
{
    [Header("Currency")]
    public int JTC = 0;
    
    [Header("Survival Stats")]
    public float maxMana = 100f;
    public float maxHunger = 150f;

    [Header("Rates & Multipliers")]
    public float corruptionRate = 1f;
    public float baseHungerDecreaseRate = 1.6f;
    public float baseHealthRecoveryRate = 1f;
    public float baseManaRecoveryFromAttackRate = 1f;
}