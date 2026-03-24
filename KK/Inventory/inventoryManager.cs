using UnityEngine;
using System;
using System.Collections;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }
    [SerializeField] private InventoryDisplay inventoryDisplay;
    [SerializeField] private InventoryDisplay quickSlotDisplay;
    public PlayerStatsHandler playerStatsHandler;


    [Header("Inventory Data")]
    public InventoryData playerInventory;
    private InventorySlot grabbedSlot = new InventorySlot();
    private bool isInventoryOpen = false;
    public int quickSlotCount = 10;
    public int currentSlotIndex = 0;
    
    private ItemHolder playerItemHolder;
    public ItemDrop itemDrop;
    public Transform PlayerTransform;

    private RectTransform StatusUI;
    private Vector2 statusInitPos;
    private RectTransform Minimap;
    private Vector2 minimapInitPos;
    public ItemObject[] starterKid;
    public int[] starterKidAmount;

    public event Action OnInventoryChanged; //เปลี่ยนทั้งหมด
    public event Action<int> OnSlotChangedByIndex; //เปลี่ยนเฉพาะช่องที่ระบุ 
    public event Action<InventorySlot> OnGrabbedItemChanged;
    public event Action<int> OnCurrentSlotIndexChanged;


    private void OnEnable()
    {
        ItemHolder holder = FindFirstObjectByType<ItemHolder>();
        if (holder != null)
        {
            // ลงทะเบียน: เมื่อ ItemHolder ส่งสัญญาณหักของ ให้เรียกใช้ ConsumeItem
            holder.OnItemUsedDataEffect += HandleItemUsedEffect;
        }
    }

    private void OnDisable()
    {
        ItemHolder holder = FindFirstObjectByType<ItemHolder>();
        if (holder != null)
        {
            holder.OnItemUsedDataEffect -= HandleItemUsedEffect;
        }
    }

    private void HandleItemUsedEffect()
    {
        // เมื่อ Action แจ้งว่าถึงจุดที่ควรหักของ ให้เรียกใช้ฟังก์ชันนี้
        ItemObject item = playerInventory.slots[currentSlotIndex].item;
        if (item is ConsumableSO consume)
        {
            ConsumeItemInCurrentSlot(consume.unitPerUse);
            
        }
    }
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        //ล้างค่าเริ่มต้นใหม่ทุกครั้งที่เริ่มเกม    
        playerInventory.Initialize();

        playerItemHolder = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<ItemHolder>();
        StatusUI = GameObject.FindWithTag("StatusUI").GetComponent<RectTransform>();
        statusInitPos = StatusUI.anchoredPosition;
        Minimap = GameObject.FindWithTag("Minimap").GetComponent<RectTransform>();
        minimapInitPos = Minimap.anchoredPosition;
    }

    private void Start()
    {
        for (int i = 0; i < starterKid.Length; i++)
        {
            AddItem(starterKid[i], starterKidAmount[i]);
        }
    }


    public InventorySlot GetGrabbedSlot() => grabbedSlot;

    public void NotifyGrabbedItemChanged() => OnGrabbedItemChanged?.Invoke(grabbedSlot);

    //--- Logic Functions ---
    #region CLICK HANDLER

    public void InventoryDropItem()
    {
        if(grabbedSlot.IsEmpty) return;
        if(PlayerTransform == null)
        {
            PlayerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        }
        Debug.Log("drop");
        Vector3 dropPos = PlayerTransform.position + (Vector3)UnityEngine.Random.insideUnitCircle * 2f;
        itemDrop.DropItemToGround(dropPos, grabbedSlot.item, grabbedSlot.amount);
        grabbedSlot.Clear();
        OnGrabbedItemChanged?.Invoke(grabbedSlot);
    }

    public void HandleClick(int index, InventoryClickType clickType)
    {
        if (index < 0 || index >= playerInventory.slots.Count) return;
        
        InventorySlot clickedSlot = playerInventory.slots[index];

        switch (clickType)
        {
            case InventoryClickType.Left:
                ProcessLeftClick(clickedSlot);
                break;
            case InventoryClickType.Right:
                ProcessRightClick(clickedSlot);
                break;
            case InventoryClickType.ShiftRight:
                ProcessShiftRightClick(clickedSlot); 
                break;
        }

        OnSlotChangedByIndex?.Invoke(index);
        OnGrabbedItemChanged?.Invoke(grabbedSlot);

        if (index == currentSlotIndex)
        {
            UpdateItemInHand();
        }
    }

    private void ProcessLeftClick(InventorySlot clicked)
    {
        if (grabbedSlot.IsEmpty) // กรณีมือว่าง: หยิบของจากช่อง
        {
            if (clicked.IsEmpty) return;
            grabbedSlot.item = clicked.item;
            grabbedSlot.amount = clicked.amount;
            clicked.Clear();
        }
        else // กรณีมีของในมือ
        {
            if (clicked.IsEmpty) // วางในช่องว่าง
            {
                clicked.item = grabbedSlot.item;
                clicked.amount = grabbedSlot.amount;
                grabbedSlot.Clear();
            }
            else if (clicked.item == grabbedSlot.item) // Stack ของชนิดเดียวกัน
            {
                int maxStack = clicked.item.maxStack;
                int canReceive = maxStack - clicked.amount;
                int toAdd = Mathf.Min(canReceive, grabbedSlot.amount);

                clicked.amount += toAdd;
                grabbedSlot.amount -= toAdd;
                if (grabbedSlot.amount <= 0) grabbedSlot.Clear();
            }
            else // สลับของ (Swap)
            {
                ItemObject tempItem = clicked.item;
                int tempAmount = clicked.amount;

                clicked.item = grabbedSlot.item;
                clicked.amount = grabbedSlot.amount;

                grabbedSlot.item = tempItem;
                grabbedSlot.amount = tempAmount;
            }
        }
    }

    private void ProcessRightClick(InventorySlot clicked)
    {
        if (grabbedSlot.IsEmpty) // กรณีมือว่าง: หยิบของจากช่อง
        {
            if (clicked.IsEmpty) return;
            grabbedSlot.item = clicked.item;
            grabbedSlot.amount = 1;
            clicked.amount -= 1;

            if (clicked.amount <= 0) clicked.Clear();
        }
        else // กรณีมีของในมือ
        {
            if (clicked.IsEmpty) // วางในช่องว่าง
            {
                clicked.item = grabbedSlot.item;
                clicked.amount = 1;
                grabbedSlot.amount -= 1;
                
                if(grabbedSlot.amount <= 0) grabbedSlot.Clear();
            }
            else if (clicked.item == grabbedSlot.item) // Stack ของชนิดเดียวกัน
            {
                int maxStack = clicked.item.maxStack;
                int canReceive = maxStack - clicked.amount;
                int toAdd = Mathf.Min(canReceive, 1);

                clicked.amount += toAdd;
                grabbedSlot.amount -= toAdd;
                if (grabbedSlot.amount <= 0) grabbedSlot.Clear();
            }
            else // ไม่ใช่ของเดียวกัน
            {
                
            }
        }
        
    }    

    private void ProcessShiftRightClick(InventorySlot clicked)
    {
         if (grabbedSlot.IsEmpty) // กรณีมือว่าง: หยิบของจากช่อง
        {
            if (clicked.IsEmpty) return;
            grabbedSlot.item = clicked.item;
            grabbedSlot.amount = Mathf.CeilToInt(clicked.amount / 2f);
            clicked.amount -= grabbedSlot.amount;

            if (clicked.amount <= 0) clicked.Clear();
        }
        else // กรณีมีของในมือ
        {
            if (clicked.IsEmpty) // วางในช่องว่าง
            {
                clicked.item = grabbedSlot.item;
                clicked.amount = Mathf.CeilToInt(grabbedSlot.amount / 2f);
                grabbedSlot.amount -= clicked.amount;
                
                if(grabbedSlot.amount <= 0) grabbedSlot.Clear();
            }
            else if (clicked.item == grabbedSlot.item) // Stack ของชนิดเดียวกัน
            {
                int maxStack = clicked.item.maxStack;
                int canReceive = maxStack - clicked.amount;
                int toAdd = Mathf.Min(canReceive, Mathf.CeilToInt(grabbedSlot.amount/2f));

                clicked.amount += toAdd;
                grabbedSlot.amount -= toAdd;
                if (grabbedSlot.amount <= 0) grabbedSlot.Clear();
            }
            else // ไม่ใช่ของเดียวกัน
            {
                
            }
        }
    }

    #endregion        

    #region grabed item management
    //คืนของในมือกลับเข้ากระเป๋า (เช่น เวลาปิดหน้าต่าง Inventory หรือกด Esc)
    public void ReturnGrabbedItemToInventory()
    {
        if (grabbedSlot.IsEmpty) return;

        int remaining = AddItem(grabbedSlot.item, grabbedSlot.amount);
        grabbedSlot.amount = remaining;
        if (grabbedSlot.amount <= 0)
            grabbedSlot.Clear();

        OnGrabbedItemChanged?.Invoke(grabbedSlot);
    }
    
    public void RemoveGrabbedItem()
    {
        if (grabbedSlot.IsEmpty) return;

        grabbedSlot.Clear();

        OnGrabbedItemChanged?.Invoke(grabbedSlot);
    }
    #endregion

    #region Add Item
    public int AddItem(ItemObject item, int amount)
    {
        if (item == null || amount <= 0) return amount;
        int remaining = amount;

        //  --- 1: เติมเข้า Stack เดิมก่อน ---
        if (item.maxStack > 1) // ทำเฉพาะไอเทมที่ Stack ได้
        {
            for (int i = 0; i < playerInventory.slots.Count; i++)
            {
                InventorySlot slot = playerInventory.slots[i];
                
                // เช็คว่าไอเทมเหมือนกัน และยังมีที่ว่างใน Stack นั้นไหม
                if (!slot.IsEmpty && slot.item == item && slot.amount < item.maxStack)
                {
                    int capacity = item.maxStack - slot.amount;
                    int toAdd = Mathf.Min(capacity, remaining);

                    slot.amount += toAdd;
                    remaining -= toAdd;

                    OnSlotChangedByIndex?.Invoke(i);
                    
                    if (remaining <= 0) break;
                }
            }
        }

        // --- PASS 2: ถ้ายังมีของเหลือ ให้หาช่องว่างเพื่อวางใหม่ ---
        if (remaining > 0)
        {
            for (int i = 0; i < playerInventory.slots.Count; i++)
            {
                InventorySlot slot = playerInventory.slots[i];

                if (slot.IsEmpty)
                {
                    int toAdd = Mathf.Min(item.maxStack, remaining);
                    
                    slot.item = item;
                    slot.amount = toAdd;
                    
                    remaining -= toAdd;

                    OnSlotChangedByIndex?.Invoke(i);

                    if (remaining <= 0) break;
                }
            }
        }

        return remaining; // คืนค่าจำนวนที่ใส่ไม่หมด (ถ้ากระเป๋าเต็ม)
    }

    public int RemoveItem(ItemObject item, int amount)
    {
        if (item == null || amount <= 0) return amount;

        int remainingToRemove = amount;

        // วนลูปจากหลังมาหน้า (หรือหน้าไปหลังก็ได้ แต่ปกติลบจาก Slot ท้ายๆ มักจะดูเป็นธรรมชาติกว่าในบางเกม)
        for (int i = playerInventory.slots.Count - 1; i >= 0; i--)
        {
            InventorySlot slot = playerInventory.slots[i];

            // เช็คว่าเป็นไอเทมชนิดที่ต้องการลบหรือไม่
            if (!slot.IsEmpty && slot.item == item)
            {
                if (slot.amount > remainingToRemove)
                {
                    // กรณีที่จำนวนใน Slot มีมากกว่าที่ต้องการลบ
                    slot.amount -= remainingToRemove;
                    remainingToRemove = 0;
                }
                else
                {
                    // กรณีที่จำนวนใน Slot น้อยกว่าหรือเท่ากับที่ต้องการลบ (ลบเกลี้ยง Slot)
                    remainingToRemove -= slot.amount;

                    // เคลียร์ค่าใน Slot ให้ว่าง
                    slot.item = null;
                    slot.amount = 0;
                }

                // แจ้ง UI ให้ Update ข้อมูลในช่องที่ i
                OnSlotChangedByIndex?.Invoke(i);

                // ถ้าลบครบจำนวนแล้ว ให้หยุดทำงานทันที
                if (remainingToRemove <= 0) break;
            }
        }

        return remainingToRemove; // ถ้าคืนค่า > 0 แสดงว่าไอเทมในกระเป๋ามีไม่พอให้ลบ
    }
    #endregion

    #region Inventory Open/Close
    public void ToggleInventory(bool isOpen)
    {
        isInventoryOpen = isOpen;
        inventoryDisplay.SetDisplayActive(isOpen);
        quickSlotDisplay.SetDisplayActive(!isOpen);
        if (isOpen) 
        {
            StatusUI.anchoredPosition = new Vector2(999, 999);
            Minimap.anchoredPosition = new Vector2(999, 999);
        }
        else 
        {
            StatusUI.anchoredPosition = statusInitPos;
            Minimap.anchoredPosition = minimapInitPos;
        }
    }
    #endregion

    //test
    #region Use Item
    public void ConsumeItemInCurrentSlot(int amountToConsume)
    {
        if (currentSlotIndex < 0 || currentSlotIndex >= playerInventory.slots.Count) return;

        InventorySlot slot = playerInventory.slots[currentSlotIndex];
        if (slot.IsEmpty) return;

        if(slot.item is ConsumableSO consume)
        {
            if(slot.amount < amountToConsume) return; // ถ้าพยายามใช้มากกว่าที่มี ให้หยุด
            slot.amount -= amountToConsume;
            
            StartCoroutine(UseConsumable(consume));

            bool isNowEmpty = slot.amount <= 0;
            if (isNowEmpty)
            {
                slot.Clear();
                UpdateItemInHand();
            }

            OnSlotChangedByIndex?.Invoke(currentSlotIndex);
        }
    }

    IEnumerator UseConsumable(ConsumableSO consume)
    {
        int healthCount = consume.healthRegenTime;
        int manaCount = consume.manaRegenTime;

        int maxCount = Mathf.Max(healthCount, manaCount);

        for (int i = 0; i < maxCount; i++)
        {
            if (i < healthCount)
            {
                playerStatsHandler.UpdateStat("health", consume.healthRestore);
            }

            if (i < manaCount)
            {
                playerStatsHandler.UpdateStat("mana", consume.manaRestore);
            }

            playerStatsHandler.UpdateStat("hunger", consume.hungerRestore);

            yield return new WaitForSeconds(1f);
        }
    }

    private IEnumerator DelayedVisualRefresh(float delay)
    {
        yield return new WaitForSeconds(delay);
        UpdateItemInHand();
    }
    #endregion

    #region Current Slot Management
    public void SetCurrentSlotIndex(int index)
    {
        if (index < 0 || index >= playerInventory.slots.Count) return;
        if(currentSlotIndex == index) return;
        currentSlotIndex = index;
        UpdateItemInHand();
        OnCurrentSlotIndexChanged?.Invoke(currentSlotIndex);
    }

    public void ScrollQuickSlot(float scrollValue)
    {
        if (scrollValue == 0) return;
        else if (scrollValue > 0)
            SetCurrentSlotIndex((currentSlotIndex - 1 + quickSlotCount) % quickSlotCount);
        else
            SetCurrentSlotIndex((currentSlotIndex + 1) % quickSlotCount);
    }

    #endregion

    #region Item In Hand
    public void UpdateItemInHand()
    {
        if (playerItemHolder != null)
        {
            InventorySlot slot = playerInventory.slots[currentSlotIndex];
            playerItemHolder.RefreshHoldingItem(slot.item);
        }
    }
    #endregion


}