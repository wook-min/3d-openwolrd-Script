using UnityEngine;

// 땅 + 전기 (대상 석화 + 풀릴 때 파열 데미지)
public class PetrificationBehavior : StatusEffectBehaviorBase
{
    public PetrificationBehavior()
    {
        effect = StatusEffectDatabase.Instance
            .GetEffect(StatusEffectType.Petrification);
    }

    public override void OnApply(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnApply(character);

        character.PauseCharacter();

        if (character.fsmManager != null)
        {
            character.BackupFSM();
            character.ChangeFSMState(new StopState(character));
        }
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

        character.ResumeCharacter();

        if (character.fsmManager != null)
        {
            character.RestorePreviousState();
        }
    }
}
