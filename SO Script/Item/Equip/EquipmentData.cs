using UnityEngine;

public enum EquipmentType
{ 
    Weapon,
    Shield,
    Armor,
}

[CreateAssetMenu(fileName = "EquipmentData", menuName = "Scriptable Objects/EquipmentData")]
public class EquipmentData : ScriptableObject
{
    [Header("기본 정보")]
    public string id;
    public EquipmentType equipmentType;
    public Sprite icon;
    public LocalizedText displayName;
    [TextArea] public string description;

    [Header("전투 장비 옵션 (검, 방패, 갑옷)")]
    public float bonusAttack;
    public float bonusDefense;
    public float bonusHP;
    public RuntimeAnimatorController overrideAnimator;
    public GameObject visualPrefab; // 장착시 모델 교체
}
