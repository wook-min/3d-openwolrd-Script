using UnityEngine;

public class WindBehavior : StatusEffectBehaviorBase
{
    private float originalSpeed;

    public WindBehavior()
    {
        effect = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Wind);
    }

    public override void OnApply(CharacterBase character)
    {
        base.OnApply(character);
        if (character.Animator != null)
        {
            originalSpeed = character.Animator.Raw.speed;
            character.Animator.Raw.speed = (originalSpeed * 0.75f);
        }
        
    }

    public override void OnTick(CharacterBase character)
    {
        base.OnTick(character);
    }

    public override void OnExpire(CharacterBase character)
    {
        base.OnExpire(character);

        if (character.Animator != null)
            character.Animator.Raw.speed = (originalSpeed);

    }
}
