using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Resource/Item")]
public class ItemObject : ScriptableObject
{
    [Header("Basic Info")]
    public int itemID;
    
    [TextArea(3, 10)]
    public string itemDescription;

    [Header("Visuals")]
    public Sprite itemSprite;
    public Sprite actionSprite;


    [Header("Settings")]
    public int maxStack = 1;
    
    [Header("Actions")]
    public ItemAction useAction;

    [Header("Animation")]
    public string animationTriggerName; // ชื่อ Trigger ใน Animator (ถ้ามี)
}


