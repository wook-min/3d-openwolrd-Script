using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnchantSystem : MonoBehaviour
{
    private HashSet<ElementType> unlocked = new(6);
    private InventoryManager inventory;
    private bool switchEquipment = false;

    [SerializeField] private List<ItemData> arrowList;
    [SerializeField] private List<ItemData> bombList;

    private void Awake()
    {
        inventory = GetComponent<InventoryManager>();
    }

    private void OnEnable()
    {
        switchEquipment = false;
    }

    public void UnlockElement(ElementType type) => unlocked.Add(type);

    public bool CanEnchant(ElementType type) => unlocked.Contains(type);

    public bool SwitchEnchant()
    {
        switchEquipment = !switchEquipment;
        return switchEquipment;
    }

    public void Enchant(ItemData itemData, ElementType element, int amount)
    {
        if (!unlocked.Contains(element))
        {
            DebugLogger.Warn($"Player doesn't have {element} equipment");
            return;
        }

        if (inventory.GetTotalItemCount(itemData) < amount)
        {
            DebugLogger.Warn($"Not Enough {itemData.name}");
            return;
        }

        inventory.Remove(itemData, amount);

        inventory.Add(GetElementByItem(element), amount);
    }

    public void EnchantAll(ItemData itemData, int amount)
    {
        int totalAmount = amount * (unlocked.Count - 1);
        inventory.Remove(itemData, totalAmount);

        for (int i = 1; i < unlocked.Count; i++)
        {
            var element = unlocked.ElementAt(i);
            inventory.Add(GetElementByItem(element), amount);
        }
    }


    private ItemData GetElementByItem(ElementType type)
    {
        return !switchEquipment ? arrowList[(int)type] : bombList[(int)type];
    }    
}
