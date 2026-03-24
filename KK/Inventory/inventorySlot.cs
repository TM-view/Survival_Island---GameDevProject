[System.Serializable]
public class InventorySlot
{
    //ถ้าเพิ่มต้องไปเพิ่มใน InventoryManager ด้วยนะ
    public ItemObject item;
    public int amount;

    public bool IsEmpty => item == null || amount <= 0;

    public InventorySlot() => Clear();

    public InventorySlot(ItemObject item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }

    public void Clear()
    {
        item = null;
        amount = 0;
    }

    public InventorySlot Clone() => new InventorySlot(item, amount);

    
}