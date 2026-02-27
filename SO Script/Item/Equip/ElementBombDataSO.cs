using UnityEngine;

[CreateAssetMenu(fileName = "ElementBombDataSO", menuName = "Scriptable Objects/ElementBombDataSO")]
public class ElementBombDataSO : ScriptableObject
{
    public ElementType elementType;         // 폭탄이 가진 속성
    public PoolObjectData bombPrefab;       // 폭탄 프리팹
    public PoolObjectData bombVFX;          // 폭발 이펙트
    public string bombSound;        // 폭발 사운드
    public ItemData bombItemData;
    

    public Texture2D bombIcon;
    public float damage;
}
