using UnityEngine;
using System.Collections.Generic;

public static class StatusInfo
{
    // 하위 상태 이상

    // 화상상태 >> 딜 50
    public static readonly StatusEffect Burn = new StatusEffect()
    {
        effectType = StatusEffectType.Burn,
        sourceElement = ElementType.Fire,
        duration = 5f,
        tickInterval = 1f,
        GaugeRequired = 2f,
        GaugePerOnce = 1f,
        damagePerTick = 10f,
    };

    // 빙결상태 >> 딜 0
    public static readonly StatusEffect Freeze = new StatusEffect()
    {
        effectType = StatusEffectType.Freeze,
        sourceElement = ElementType.Ice,
        duration = 7f,
        tickInterval = 0f,
        GaugeRequired = 4f,
        GaugePerOnce = 1f,
        damagePerTick = 0f,
    };

    // 감전상태 >> 딜 30
    public static readonly StatusEffect Shock = new StatusEffect()
    {
        effectType = StatusEffectType.Shock,
        sourceElement = ElementType.Electric,
        duration = 2f,
        tickInterval = 1f,
        GaugeRequired = 3f,
        GaugePerOnce = 1f,
        damagePerTick = 15f,
    };

    // 바람얽힘상태(슬로우) >> 딜 0
    public static readonly StatusEffect Wind = new StatusEffect()
    {
        effectType = StatusEffectType.Wind,
        sourceElement = ElementType.Wind,
        duration = 3f,
        tickInterval = 0f,
        GaugeRequired = 2f,
        GaugePerOnce = 1f,
        damagePerTick = 0f,
    };

    // 땅 : 침묵 상태 >> 딜 0
    public static readonly StatusEffect Ground = new StatusEffect()
    {
        effectType = StatusEffectType.Ground,
        sourceElement = ElementType.Earth,
        duration = 5f,
        tickInterval = 0f,
        GaugeRequired = 3f,
        GaugePerOnce = 1f,
        damagePerTick = 0f,
    };

    // 상위 상태 이상

    // 불 + 바람 (화상 강화 : 도트뎀 확산 + 지속시간 증가) >> 총 딜 150
    public static readonly StatusEffect Wildfire = new StatusEffect()
    {
        effectType = StatusEffectType.Wildfire,
        sourceElement = ElementType.None,
        duration = 10f,
        tickInterval = 1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 15f,
    };

    // 불 + 땅(도트 해제 + 적이면 순간적인 결산 딜) >> 일단 딜 100
    public static readonly StatusEffect EnforceBurn = new StatusEffect()
    {
        effectType = StatusEffectType.EnforceBurn,
        sourceElement = ElementType.None,
        duration = 0.1f,
        tickInterval = 0.1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 100f,
    };

    // 얼음 + 땅 (동결 강화 + 도트뎀 증가 + 지속시간 증가) >> 딜 100
    public static readonly StatusEffect FrostExplosion = new StatusEffect()
    {
        effectType = StatusEffectType.FrostExplosion,
        sourceElement = ElementType.None,
        duration = 15f,
        tickInterval = 1.5f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 10f,
    };

    // 얼음 + 불 (빙결 해제 + 적이면 순간적인 결산 딜) >> 딜 70
    public static readonly StatusEffect EnforceFreeze = new StatusEffect()
    {
        effectType = StatusEffectType.EnforceFreeze,
        sourceElement = ElementType.None,
        duration = 0.1f,
        tickInterval = 0.1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 70f,
    };

    // 번개 + 불 (트루뎀 강화 + 하늘에서 낙뢰) >> 딜 60 + 틱마다 낙뢰 5(방어력 관통 데미지)
    public static readonly StatusEffect ThunderBreak = new StatusEffect()
    {
        effectType = StatusEffectType.ThunderBreak,
        sourceElement = ElementType.None,
        duration = 6f,
        tickInterval = 1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 10f,
    };

    // 번개 + 얼음 (마비 해제 + 적이면 넉백 + 피해) >> 딜 40
    public static readonly StatusEffect EnforceShock = new StatusEffect()
    {
        effectType = StatusEffectType.Shock,
        sourceElement = ElementType.None,
        duration = 0.1f,
        tickInterval = 0.1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 40f,
    };

    // 바람 + 얼음 (넉백 + 서리 도트뎀) >> 딜 120
    public static readonly StatusEffect Blizzard = new StatusEffect()
    {
        effectType = StatusEffectType.Blizzard,
        sourceElement = ElementType.None,
        duration = 6f,
        tickInterval = 1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 20f,
    };

    // 바람 + 전기 (얽힘 해제 + 적이면 주변 감전 데미지) >> 딜 70(방관)
    public static readonly StatusEffect EnforceWind = new StatusEffect()
    {
        effectType = StatusEffectType.EnforceWind,
        sourceElement = ElementType.None,
        duration = 0.1f,
        tickInterval = 0.1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 70f,
    };

    // 땅 + 전기 (대상 석화 + 풀릴 때 파열 데미지) >> 딜 80(방관)
    public static readonly StatusEffect Petrification = new StatusEffect()
    {
        effectType = StatusEffectType.Petrification,
        sourceElement = ElementType.None,
        duration = 7f,
        tickInterval = 7f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 80f,
    };

    // 땅 + 바람 (둔화 해제 + 적이면 결산 딜) >> 딜 60
    public static readonly StatusEffect EnforceGround = new StatusEffect()
    {
        effectType = StatusEffectType.EnforceGround,
        sourceElement = ElementType.None,
        duration = 0.1f,
        tickInterval = 0.1f,
        GaugeRequired = 1f,
        GaugePerOnce = 1f,
        damagePerTick = 60f,
    };
}
