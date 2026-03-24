using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class SlotUI : MonoBehaviour
{
    [Header("Base Visuals")]
    public Image itemIcon;
    public TextMeshProUGUI amountText;
    public GameObject frameHighlight; // สำหรับ QuickSlot หรือตอนเลือก

    public int slotIndex; // Index อ้างอิงใน Data

    public virtual void UpdateSlotUI(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            itemIcon.enabled = false;
            amountText.text = "";
        }
        else
        {
            itemIcon.sprite = slot.item.itemSprite;
            itemIcon.enabled = true;
            // แสดงจำนวนเฉพาะเมื่อมากกว่า 1 (ช่วยให้ UI สะอาดขึ้น)
            amountText.text = slot.amount > 1 ? slot.amount.ToString() : "";
        }
    }

    public virtual void UpdateSlotUINoText(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            itemIcon.enabled = false;
        }
        else
        {
            itemIcon.sprite = slot.item.itemSprite;
            itemIcon.enabled = true;
        }
    }

    public virtual void SetSelected(bool isSelected)
    {
        if (frameHighlight != null) frameHighlight.SetActive(isSelected);
    }
}