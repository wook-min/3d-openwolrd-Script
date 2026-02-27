using UnityEngine;

public static class ElementalReactionSystem
{
    // sourceElement = 
    public static bool TryReact
    (ElementType sourceElement, ElementType newElement, out StatusEffectType result)
    {
        result = StatusEffectType.None;

        if (sourceElement == ElementType.None || newElement == ElementType.None) 
            return false;

        // 불 + 땅 = 불 결산
        if (sourceElement == ElementType.Fire && newElement == ElementType.Earth)
        {
            result = StatusEffectType.EnforceBurn;
            return true;
        }

        // 불 + 바람
        if (sourceElement == ElementType.Fire && newElement == ElementType.Wind)
        {
            result = StatusEffectType.Wildfire;
            return true;
        }

        // 얼음 + 불
        if (sourceElement == ElementType.Ice && newElement == ElementType.Fire)
        {
            result = StatusEffectType.EnforceFreeze;
            return true;
        }

        // 얼음 + 땅
        if (sourceElement == ElementType.Ice && newElement == ElementType.Earth)
        {
            result = StatusEffectType.FrostExplosion;
            return true;
        }

        // 번개 + 얼음
        if (sourceElement == ElementType.Electric && newElement == ElementType.Ice)
        {
            result = StatusEffectType.EnforceShock;
            return true;
        }

        // 번개 + 불
        if (sourceElement == ElementType.Electric && newElement == ElementType.Fire)
        {
            result = StatusEffectType.ThunderBreak;
            return true;
        }

        // 바람 + 전기
        if (sourceElement == ElementType.Wind && newElement == ElementType.Electric)
        {
            result = StatusEffectType.EnforceWind;
            return true;
        }

        // 바람 + 얼음
        if (sourceElement == ElementType.Wind && newElement == ElementType.Ice)
        {
            result = StatusEffectType.Blizzard;
            return true;
        }

        // 땅 + 바람
        if (sourceElement == ElementType.Earth && newElement == ElementType.Wind)
        {
            result = StatusEffectType.EnforceGround;
            return true;
        }

        // 땅 + 전기
        if (sourceElement == ElementType.Earth && newElement == ElementType.Electric)
        {
            result = StatusEffectType.Petrification;
            return true;
        }

        return false;
    }
}
