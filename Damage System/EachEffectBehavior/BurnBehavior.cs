using UnityEngine;

public class BurnBehavior : StatusEffectBehaviorBase
{
    public BurnBehavior()
    {
        effect = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Burn);
    }

    // 화상은 틱당 데미지를 부여. 틱당 데미지를 입고, 그때마다 약간의 무적 부여.

    public override void OnApply(CharacterBase character) 
    {
        base.OnApply(character);
    }

    public override void OnTick(CharacterBase character)
    {
        base.OnTick(character);
        var amount = CalculateStatusEffDamage.CalculateDamage
            (StatusInfo.Burn, character);

        character.TakeDamage(amount);
        character.SetInvincible(0.5f);

        // TODO: 캐릭터 깜빡깜빡 무적 처리 이펙트 고려.(근데 이거는
        // 캐릭터베이스에서 invincible이 true 일때 처리하는 게 맞을듯)
    }

    public override void OnExpire(CharacterBase character) 
    {
        base.OnExpire(character);
    }
}
