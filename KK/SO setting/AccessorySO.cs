using UnityEngine;

[CreateAssetMenu(fileName = "New Accessory", menuName = "Resource/Accessory")]
public class AccessoryObject : ItemObject
{
    [Header("Stats Boost")]
    public float bonusMaxMana;
    public float bonusDefense;
    public float bonusMovementSpeed;
}