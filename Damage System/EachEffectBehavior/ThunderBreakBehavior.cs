using UnityEngine;

// 번개 + 불 (트루뎀 강화 + 하늘에서 낙뢰) >> 딜 60 + 틱마다 낙뢰 5(방어력 관통 데미지)
public class ThunderBreakBehavior : StatusEffectBehaviorBase
{
    private GameObject effPrefab;


    public ThunderBreakBehavior()
    {
        effect = StatusEffectDatabase.Instance.
            GetEffect(StatusEffectType.ThunderBreak);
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

        var damage = CalculateStatusEffDamage.CalculateDamage
            (effect, character);
        character.TakeDamage(damage);

        if (effect.effectPrefab != null)
        {
            effPrefab = PoolManager.Instance.Get(effect.effectPrefab);
            effPrefab.transform.position = 
                character.transform.position + Vector3.up * 10f;
        }
    }

    public override void OnExpire(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnExpire(character);
    }
}
