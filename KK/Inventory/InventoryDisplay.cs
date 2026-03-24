using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[RequireComponent(typeof(CanvasGroup))]
public class InventoryDisplay : MonoBehaviour
{
    [Header("References")]
    public InventoryData targetData;
    public GameObject slotPrefab;
    public Transform container;
    
    [Header("Slot Settings")]
    public int startIndex = 0; //เริ่มช่องที่เท่าไหร่ใน InventoryData
    public int numberOfSlots = 30; //จำนวนช่องที่จะแสดง


    protected List<InventorySlotUI> uiSlots = new List<InventorySlotUI>();
    protected CanvasGroup canvasGroup;

    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    protected virtual void Start()
    {
        SetupUI();

        if(InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged += RefreshAllSlots;
            InventoryManager.Instance.OnSlotChangedByIndex += RefreshSpecificSlot;
        }
        RefreshAllSlots();
    }

    public virtual void SetupUI()
    {
        if(targetData == null) return;

        //ล้าง UI เดิมก่อนสร้างใหม่ในครั้งแรก
        foreach(Transform child in container) Destroy(child.gameObject);
        uiSlots.Clear();

        int count = Mathf.Min(numberOfSlots, targetData.slots.Count);
        for (int i = 0; i < count; i++)
        {
            int actualIndex = startIndex + i;                   //คำนวณ index ของช่องใน InventoryData
            var go = Instantiate(slotPrefab, container);        //แปะ SlotPrefab ลงใน grid layout
            var slotUI = go.GetComponent<InventorySlotUI>();

            slotUI.slotIndex = actualIndex;
            slotUI.OnSlotClickedEvent += HandleSlotClicked;

            uiSlots.Add(slotUI);
        }
    }

    private void RefreshSpecificSlot(int changedIndex)
    {
        int localIndex = changedIndex - startIndex;
        if (localIndex >= 0 && localIndex < uiSlots.Count)
        {
            uiSlots[localIndex].UpdateSlotUI(targetData.slots[changedIndex]);
        }
    }

    public virtual void RefreshAllSlots()
    {
        if(targetData == null || uiSlots.Count == 0) return;
        
        foreach (var uiSlot in uiSlots)
        {
            if (uiSlot.slotIndex < targetData.slots.Count)
            {
                uiSlot.UpdateSlotUI(targetData.slots[uiSlot.slotIndex]);
            }
        }
    }

    public virtual void RefreshHighlights() 
    {
        // Class แม่ (Inventory ทั่วไป) ค่าเริ่มต้นคือไม่ต้อง Highlight อะไรเลย
        foreach(var slot in uiSlots) slot.SetSelected(false);
    }

    public virtual void SetDisplayActive(bool isActive)
    {
        canvasGroup.alpha = isActive ? 1f : 0f;
        canvasGroup.interactable = isActive;
        canvasGroup.blocksRaycasts = isActive;

        if (isActive) RefreshAllSlots();
    }

    protected virtual void HandleSlotClicked(int index, InventoryClickType clickType)
    {
        InventoryManager.Instance.HandleClick(index, clickType);
    }

    

    protected virtual void OnDestroy()
    {
        if(InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnSlotChangedByIndex -= RefreshSpecificSlot;
            InventoryManager.Instance.OnInventoryChanged -= RefreshAllSlots;
        }
    }


}