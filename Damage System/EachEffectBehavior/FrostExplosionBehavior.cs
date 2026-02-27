using UnityEngine;
using UnityEngine.TextCore.Text;

// 얼음 + 땅 (동결 강화 + 도트뎀 증가 + 지속시간 증가)
public class FrostExplosionBehavior : StatusEffectBehaviorBase
{
    public FrostExplosionBehavior()
    {
        effect = StatusEffectDatabase.Instance.
            GetEffect(StatusEffectType.FrostExplosion);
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
