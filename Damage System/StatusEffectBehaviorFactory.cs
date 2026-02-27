using System.Collections.Generic;

public static class StatusEffectBehaviorFactory
{
    private static readonly Dictionary<StatusEffectType, IStatusEffectBehavior>
        dic = new(16);

    public static IStatusEffectBehavior Create(StatusEffectType type)
    {
        if (dic.TryGetValue(type, out var behavior)) return behavior;

        behavior = type switch
        {
            // 앞으로 추가할때마다 추가로 적으시면 됩니다.
            StatusEffectType.Burn => new BurnBehavior(),
            StatusEffectType.Freeze => new FreezeBehavior(),
            StatusEffectType.Shock => new ShockBehavior(),
            StatusEffectType.Wind => new WindBehavior(),
            StatusEffectType.Ground => new GroundBehavior(),

            StatusEffectType.Wildfire => new WildfireBehavior(),
            StatusEffectType.EnforceBurn => new EnforceBurnBehavior(),
            StatusEffectType.FrostExplosion => new FrostExplosionBehavior(),
            StatusEffectType.EnforceFreeze => new EnforceFreezeBehavior(),
            StatusEffectType.ThunderBreak => new ThunderBreakBehavior(),
            StatusEffectType.EnforceShock => new EnforceShockBehavior(),
            StatusEffectType.Blizzard => new BlizzardBehavior(),
            StatusEffectType.EnforceWind => new EnforceWindBehavior(),
            StatusEffectType.Petrification => new PetrificationBehavior(),
            StatusEffectType.EnforceGround => new EnforceGroundBehavior(),
            _ => null
        };

        if (behavior != null)
            dic[type] = behavior;

        return behavior;
    }
}
