using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : SingletonBase<InventoryManager>
{

    private Dictionary<ItemCategory, List<InventorySlot>> categorizedInventory;
    private List<InventorySlot> currentInventory;

    protected override void Awake()
    {
        base.Awake();

        categorizedInventory = new Dictionary<ItemCategory, List<InventorySlot>>();

        foreach (ItemCategory category in Enum.GetValues(typeof(ItemCategory)))
        {
            categorizedInventory[category] = new List<InventorySlot>();
        }
    }

    private void OnEnable()
    {
        
    }

    public void SwitchTab(ItemCategory category)
    {
        if (categorizedInventory.TryGetValue(category, out var inventory))
        {
            currentInventory = inventory;
        }
    }

    public void Add(ItemData item, int amount)
    {
        List<InventorySlot> inputInventory;

        inputInventory = categorizedInventory[item.category];

        foreach (var slot in inputInventory)
        {
            if (slot.CanStack(item))
            {
                int addable = item.maxStack - slot.count;
                int toAdd = Mathf.Min(addable, amount);

                slot.count += toAdd;
                amount -= toAdd;

                if (amount <= 0) return;
            }
        }

        while (amount > 0)
        {
            int toAdd = Mathf.Min(item.maxStack, amount);
            inputInventory.Add(new InventorySlot { item = item, count = toAdd });
            amount -= toAdd;
        }
    }

    public int GetTotalItemCount(ItemData item)
    {
        int total = 0;
        var list = categorizedInventory[item.category];
        foreach (var slot in list)
        {
            if (slot.item == item)
                total += slot.count;
        }

        return total;
    }

    public int GetTotalItemCountById(string itemId)
    {
        int total = 0;

        foreach (var category in categorizedInventory.Values)
        {
            foreach (var slot in category)
            {
                if (slot.item.id == itemId)
                    total += slot.count;
            }

        }

        return total;
    }

    public bool Remove(ItemData item, int amount)
    {
        List<InventorySlot> outputInventory = categorizedInventory[item.category];

        for (int i = 0; i < outputInventory.Count; i++)
        {
            var slot = outputInventory[i];
            if (slot.item == item)
            {
                if (slot.count >= amount)
                {
                    slot.count -= amount;
                    if (slot.count <= 0)
                    {
                        outputInventory.RemoveAt(i);
                    }
                    return true;
                }
                else
                {
                    amount -= slot.count;
                    outputInventory.RemoveAt(i);
                    i--;
                }
            }
        }
        return false;
    }

    public void Sort(SortType type)
    {
        switch (type)
        {
            case SortType.Name:
                currentInventory.Sort((a, b) => a.item.displayName.GetText
                (LanguageManager.CurrentLanguage).CompareTo
                (b.item.displayName.GetText(LanguageManager.CurrentLanguage)));
                break;

            case SortType.Price:
                currentInventory.Sort((a, b) => b.item.baseSellPrice.CompareTo
                (a.item.baseSellPrice));
                break;
        }
    }

    public void AutoSort()
    {
        Sort(SortType.Name);
    }

}

public enum SortType
{
    Name,       // 이름별 정렬
    Price,      // 가격별 정렬
}


