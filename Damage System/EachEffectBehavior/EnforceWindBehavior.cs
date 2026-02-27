using UnityEngine;

// 바람 + 전기 (얽힘 해제 + 적이면 주변 감전 데미지)
// vfx effect가 주변으로 확산. 추가적인 trigger용 collider가 필요
// 아마 vfx에도 collider가 있을것.
public class EnforceWindBehavior : StatusEffectBehaviorBase
{
    public EnforceWindBehavior()
    {
        effect = StatusEffectDatabase.Instance.
            GetEffect(StatusEffectType.EnforceWind);
    }

    public override void OnApply(CharacterBase character)
    {
        if (character.IsPlayer) return;
        
        base.OnApply(character);
    }

    public override void OnTick(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnTick(character);

        if (effect.effectPrefab != null)
        {
            var shockwave = PoolManager.Instance.Get(effect.effectPrefab);
            shockwave.transform.position = character.transform.position;
        }
    }

    public override void OnExpire(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnExpire(character);
    }
}
