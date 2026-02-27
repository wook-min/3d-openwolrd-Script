using UnityEngine;

public static class CalculateStatusEffDamage
{
    public static float CalculateDamage(StatusEffect effect, CharacterBase target)
    {
        float damage = effect.damagePerTick;
        float def = Mathf.Max(1f, target.GetDefense());
        float defFactor = 100f / (100f + def);

        switch (effect.effectType)
        {
            case StatusEffectType.Shock:
            case StatusEffectType.ThunderBreak:
            case StatusEffectType.EnforceShock:
            case StatusEffectType.EnforceWind:
            case StatusEffectType.Petrification:
                defFactor = 1f;
                break;

            default:
                defFactor = 100f / (100f + def);
                break;

        }
        
        damage *= defFactor;
        float hpRatio = 0.005f;
        damage += target.MaxHP * hpRatio;

        return Mathf.Max(1f, damage);
    }
}
