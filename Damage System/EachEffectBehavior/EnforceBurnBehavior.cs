using UnityEngine;

public class EnforceBurnBehavior : StatusEffectBehaviorBase
{
    public EnforceBurnBehavior()
    { effect = StatusEffectDatabase.Instance.
            GetEffect(StatusEffectType.EnforceBurn); }

    public override void OnApply(CharacterBase character)
    {
        base.OnApply(character);
    }

    public override void OnTick(CharacterBase character)
    {
        base.OnTick(character);

        if (character.IsPlayer) return;

        var damage = CalculateStatusEffDamage.CalculateDamage(effect, character);
        character.TakeDamage(damage);
    }

    public override void OnExpire(CharacterBase character)
    {
        base.OnExpire(character);
    }
}
