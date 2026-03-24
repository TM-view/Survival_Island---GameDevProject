using UnityEngine;

public enum PerkCategory { Buff, Debuff}

[CreateAssetMenu(fileName = "New Passive", menuName = "Perks/Passive")]
public class PassivePerkSO : BasePerkSO 
{
    [Header("Category")]
    public PerkCategory category;

    [Header("Stat Bonus")]
    public float bonusMaxHP;
    public float bonusDefense;
    public float bonusMaxMana;
    public float bonusMovementSpeed;
}