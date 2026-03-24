using UnityEngine;

public enum PerkType { PassiveOnly, Active_Explosion, Active_Fireball }

[CreateAssetMenu(fileName = "New Perk", menuName = "Perks/Perk")]
public class PerkSO : ScriptableObject
{
    public string perkName;
    public Sprite perkIcon;
    public PerkType type;
    
    [Header("Passive Stats")]
    public float bonusMaxHP;
    public float bonusDefense;
    public float bonusMaxMana;
    public float bonusMovementSpeed;

    [Header("Active/Skill Stats")] // เพิ่มส่วนนี้
    public float skillDamage;
    public float skillRadius;
    public float skillCooldown;
    public float manaCost;
    public GameObject fireballPrefab;
    public GameObject ExplosinPrefab;
}