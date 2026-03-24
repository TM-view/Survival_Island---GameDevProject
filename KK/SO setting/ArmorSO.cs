using UnityEngine;

public enum ArmorType { Head, Chest, Legs }

[CreateAssetMenu(fileName = "New Armor", menuName = "Resource/Armor")]
public class ArmorObject : ItemObject
{
    [Header("Armor Specific")]
    public ArmorType armorType; // ใส่ส่วนไหน?
    public int defense;         // พลังป้องกัน
    
}