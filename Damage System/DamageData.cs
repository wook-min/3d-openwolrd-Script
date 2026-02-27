using TMPro;
using UnityEngine;

public class DamageData
{
    public float amount;
    public HitArea hitPoint;
    public ElementType element;
    public DamageSourceType sourceType;

    public bool ignoreDefense;
    public CharacterBase attacker;

    
}

public enum HitArea
{
    Body,       // 1배
    Head,       // 2배
    Limbs       // 0.75배 (팔, 다리만)
}
