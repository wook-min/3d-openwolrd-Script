using System.Collections.Generic;
using UnityEngine;

public class ElementWeaknessSystem 
{
    private HashSet<ElementType> immuneElements = new();

    public void AddImmunity(ElementType element) => immuneElements.Add(element);

    public bool IsImmuneTo(ElementType element) => immuneElements.Contains(element);

    public void RemoveImmunity(ElementType element) => immuneElements.Remove(element);
    public void ClearAllImmunities() => immuneElements.Clear();
}
