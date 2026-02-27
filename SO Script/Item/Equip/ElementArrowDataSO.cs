using UnityEngine;

[CreateAssetMenu(fileName = "ElementArrowDataSO", menuName = "Scriptable Objects/ElementArrowDataSO")]
public class ElementArrowDataSO : ScriptableObject
{
    public ElementType elementType;
    public PoolObjectData arrowPrefab;   // 화살 본체
    public PoolObjectData tipVFX;        // 충돌 시 이펙트
    public string arrowTrailVFX; // 화살촉에서 발생하는 이펙트
    public string arrowSound;    // 화살 쏘아지는 사운드

    public ItemData itemData;
    public Texture2D icon;
    public float damage;
}
