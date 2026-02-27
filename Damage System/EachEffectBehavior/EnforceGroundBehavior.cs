using UnityEngine;

// 땅 + 바람 (둔화 해제 + 적이면 결산 딜)
public class EnforceGroundBehavior : StatusEffectBehaviorBase
{
    public EnforceGroundBehavior()
    {
        effect = StatusEffectDatabase.Instance
            .GetEffect(StatusEffectType.EnforceGround);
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

        var damage = CalculateStatusEffDamage.CalculateDamage(effect, character);
        character.TakeDamage(damage);
    }

    public override void OnExpire(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnExpire(character);
    }
}
