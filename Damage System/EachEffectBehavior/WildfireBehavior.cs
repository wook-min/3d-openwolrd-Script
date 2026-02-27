using UnityEngine;

public class WildfireBehavior : StatusEffectBehaviorBase
{
    // 불 + 바람 (화상 강화 : 도트뎀 확산 + 지속시간 증가)
    // 지속시간 증가는 duration 증가로 해결
    // 도트뎀 확산은 effectPrefab으로 걸린 대상 밑을 기준으로 도트 장판 생성
    // 데미지는 기존 화상상태인 burn의 데미지가 적에게 주어지고,
    // 장판에서 따로 데미지 계산을 하되, 장판 데미지는 wildfire의 계수로 한다.

    private StatusEffect burnEff;
    public WildfireBehavior()
    {
        effect = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Wildfire);
        burnEff = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Burn);
    }

    public override void OnApply(CharacterBase character)
    {
        base.OnApply(character);

        if (effect.effectPrefab)
        {
            effectPrefab = PoolManager.Instance.Get(effect.effectPrefab);
            effectPrefab.transform.position = character.transform.position;
        }
    }

    public override void OnTick(CharacterBase character)
    {
        base.OnTick(character);
        var damage = CalculateStatusEffDamage.CalculateDamage(burnEff, character);
        character.TakeDamage(damage);
    }

    public override void OnExpire(CharacterBase character)
    {
        base.OnExpire(character);

        if (effectPrefab.activeSelf)
        {
            PoolManager.Instance.ReturnToPool(effectPrefab);
        }
    }
}
