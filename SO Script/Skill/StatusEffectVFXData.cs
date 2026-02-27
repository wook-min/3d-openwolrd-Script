using UnityEngine;

[CreateAssetMenu(fileName = "StatusEffectVFXData", menuName = "Scriptable Objects/StatusEffectVFXData")]
public class StatusEffectVFXData : ScriptableObject
{
    public StatusEffectType effectType;
    public PoolObjectData vfxPoolData;
}
