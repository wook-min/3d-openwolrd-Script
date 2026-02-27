
// 얼음 + 불 (빙결 해제 + 적이면 순간적인 결산 딜)
public class EnforceFreezeBehavior : StatusEffectBehaviorBase
{
    public EnforceFreezeBehavior()
    {
        effect = StatusEffectDatabase.Instance.GetEffect
            (StatusEffectType.EnforceFreeze);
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
