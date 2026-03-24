using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewInventoryData", menuName = "Inventory/Data")]
public class InventoryData : ScriptableObject
{
    public int maxSlots = 30;
    public List<InventorySlot> slots = new List<InventorySlot>();
    
    public void Initialize()
    {
        if (slots.Count != maxSlots)
        {
            slots = new List<InventorySlot>(maxSlots);
            for (int i = 0; i < maxSlots; i++) slots.Add(new InventorySlot());
        }
        else
        {
            foreach (var slot in slots) slot.Clear();
        }
    }

    public void RemoveItem(ItemObject item, int amount)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.item == item)
            {
                slot.amount -= amount;

                if (slot.amount <= 0)
                {
                    slot.item = null;
                    slot.amount = 0;
                }

                return;
            }
        }
    }

    public bool HasItem(ItemObject item)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.item == item && slot.amount > 0)
            {
                return true;
            }
        }

        return false;
    }
}