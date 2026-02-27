using System.Collections.Generic;
using UnityEngine;

public class StatusEffectDatabase : SingletonBase<StatusEffectDatabase>
{
    // SO화 한 상태 이상 프리팹을 가져오는 툴.
    // 유사 싱글톤으로 되어 있으며, get을 사용할 것.


    [SerializeField]
    private StatusEffect[] effects;

    private Dictionary<StatusEffectType, StatusEffect> effectMap;

    protected override void Awake()
    {
        base.Awake();

        effectMap = new Dictionary<StatusEffectType, StatusEffect>();
        foreach (var effect in effects)
        {
            if (effect != null)
            {
                effectMap[effect.effectType] = effect;
            }

        }
    }

    public StatusEffect GetEffect(StatusEffectType type)
    {
        effectMap.TryGetValue(type, out var effect);
        return effect;
    }

    public StatusEffect GetByElement(ElementType type)
    {
        StatusEffectType Type = type switch
        {
            ElementType.Fire => StatusEffectType.Burn,
            ElementType.Ice => StatusEffectType.Freeze,
            ElementType.Electric => StatusEffectType.Shock,
            ElementType.Wind => StatusEffectType.Wind,
            ElementType.Earth => StatusEffectType.Ground,
            _ => StatusEffectType.None
        };

        if (Type == StatusEffectType.None) return null;
        else
        {
            effectMap.TryGetValue(Type, out var effect);
            return effect;
        }
    }
}
