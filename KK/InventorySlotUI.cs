using UnityEngine;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;

public class InventorySlotUI : SlotUI, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Action<int, InventoryClickType> OnSlotClickedEvent;
    GameObject DescriptionOBJ;
    RectTransform DescriptionRect;
    Text DescriptionText;
    Image DescriptionImage;
    Canvas DescriptionCanvas;
    public InventoryData playerInventory;
    RectTransform canvasRect;
    GameObject mouseCursor;
    public Image image;
    public ItemObject thisItem = null;

    void Start()
    {
        DescriptionOBJ = GameObject.FindGameObjectWithTag("DescriptionPanel");
        DescriptionText = DescriptionOBJ.transform.GetChild(0).GetComponent<Text>();
        image = gameObject.transform.GetChild(2).GetComponent<Image>();
        canvasRect = DescriptionOBJ.transform.parent.GetComponent<RectTransform>();
        DescriptionRect = DescriptionOBJ.GetComponent<RectTransform>();
        DescriptionImage = DescriptionOBJ.GetComponent<Image>();
        DescriptionCanvas = DescriptionOBJ.transform.parent.GetComponent<Canvas>();
        mouseCursor = GameObject.FindGameObjectWithTag("MoveCursor");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        thisItem = null;
        Sprite sprite = image.sprite;
        if (sprite != null || !mouseCursor.transform.GetChild(0).gameObject.activeSelf)
        {
            foreach (InventorySlot slot in playerInventory.slots)
            { 
                if (slot.item != null)
                {
                    if (slot.item.itemSprite == sprite)
                    {
                        thisItem = slot.item;
                        break;
                    }             
                }  
            }

            if (thisItem == null)
                return;

            Vector2 localPoint;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                Input.mousePosition,
                DescriptionCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : DescriptionCanvas.worldCamera,
                out localPoint
            );

            DescriptionRect.anchoredPosition = localPoint + new Vector2(0f, 100f);
            DescriptionImage.color = new Color(1f, 1f, 1f, 0.5f);

            string newText = $"<b>{thisItem.name}</b>\nDescription : {thisItem.itemDescription}\n";
            switch (thisItem)
            {
                case WeaponSO weapon:
                    DescriptionText.text = newText + $"Damage : {weapon.weaponPower}\nAxeDamage : {weapon.axePower}\nPickaxeDamage : {weapon.pickaxePower}";
                    break;

                case ArmorObject armor:
                    DescriptionText.text = newText + $"Type : {armor.armorType}\nDefense : {armor.defense}";
                    break;

                case AccessoryObject accessory:
                    DescriptionText.text = newText + $"MaxMana : {accessory.bonusMaxMana}\nDefense : {accessory.bonusDefense}\nMovementSpeed : {accessory.bonusMovementSpeed}";
                    break;

                case ConsumableSO consumable:
                    DescriptionText.text = newText + $"HealthRestore : {consumable.healthRestore / consumable.healthRegenTime}\nManaRestore : {consumable.manaRestore}\nHungerRestore : {consumable.hungerRestore}\nHealthRestore x {consumable.healthRegenTime}\nManaRestore x {consumable.manaRegenTime}";
                    break;

                default:
                    DescriptionText.text = newText;
                    break;
            }
        }      
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        RemoveText();
    }

    void RemoveText()
    {
        DescriptionOBJ.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
        DescriptionText.text = "";
        thisItem = null;
    }

    public virtual void OnPointerClick(PointerEventData eventData)
    {
        InventoryClickType type = InventoryClickType.None;

        if (eventData.button == PointerEventData.InputButton.Left)
            type = InventoryClickType.Left;
        else if (eventData.button == PointerEventData.InputButton.Right)
            type = InputHandler.Instance.IsShiftPressed ? InventoryClickType.ShiftRight : InventoryClickType.Right;
        
        image.sprite = null;
        OnSlotClickedEvent?.Invoke(slotIndex, type);
    }
}