using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public ItemData item;
    public int count;

    public bool IsEmpty => item == null || count <= 0;
    public bool IsFull => item != null && count >= item.maxStack;

    public bool CanStack(ItemData newItem)
    {
        return item == newItem && !IsFull;
    }
}
