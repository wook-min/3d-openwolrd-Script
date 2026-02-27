using UnityEngine;

public enum ItemCategory
{
    Euipment,       // 장비
    Consumable,     // 소모품
    Currency,       // 재화
    etc,            // 기타
    Quest,          // 퀘스트 전용 템
}

public enum ItemFunction
{
    Heal, Buff, Damage, KeyItem, SellOnly
}

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("기본 정보")]
    public string id;                       // 고유 ID
    public LocalizedText displayName;       // 실제 이름
    public Texture2D icon;
    [SerializeField] public PoolObjectData prefab;

    [TextArea]
    public LocalizedText description;

    [Header("카테고리 및 기능")]
    public ItemCategory category;
    public ItemFunction funtion;

    [Header("스택 및 가치")]
    public int maxStack = 1;
    public int baseSellPrice = 0;

    [Header("효과 수치")]
    public int healAmount;
    public int buffAmount;
    public int damageAmount;

    [Header("기타 조건")]
    public string regionID;     // 지역 가치용
    public string questID;      // 퀘스트 아이템 전용
}
