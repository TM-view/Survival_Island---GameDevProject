using UnityEngine;

public enum WeaponType { Sword, Wand, Bow, Axe, Pickaxe }

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Resource/Weapon")]
public class WeaponSO : ItemObject
{
    public WeaponType weaponType;
    public float weaponPower;
    public float axePower;
    public float pickaxePower;
    public float knockback;
}
