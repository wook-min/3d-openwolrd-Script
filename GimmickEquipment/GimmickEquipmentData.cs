using UnityEngine;

[CreateAssetMenu(fileName = "GimmickEquipmentData", menuName = "Scriptable Objects/GimmickEquipmentData")]
public class GimmickEquipmentData : ScriptableObject
{
    public string gimmicKey;
    public Sprite icon;
    public LocalizedText displayName;
    public GameObject behaviorPrefab; // IGimmickBehavior 컴포넌트를 가진 프리팹
}
