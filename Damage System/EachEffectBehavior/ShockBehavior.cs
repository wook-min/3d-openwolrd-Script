using System.Collections;
using UnityEngine;

public class ShockBehavior : StatusEffectBehaviorBase
{
    public ShockBehavior()
    { effect = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Shock); }

    public override void OnApply(CharacterBase character)
    {
        base.OnApply(character);
    }

    public override void OnTick(CharacterBase character)
    {
        base.OnTick(character);
        float damage = CalculateStatusEffDamage.CalculateDamage(effect, character);
        character.TakeDamage(damage);

        if (character.isParalyzed) return;

        character.isParalyzed = true;

        if (character.fsmManager != null &&
            character.fsmManager.currentFSMState is not FlinchState)
        {
            character.ChangeFSMState
                (new FlinchState(character));
        }
        else
        {
            character.StartCoroutine(TemporaryFreeze(character, 0.2f));
        }
    }

    public override void OnExpire(CharacterBase character)
    {
        base.OnExpire(character);
    }

    private IEnumerator TemporaryFreeze(CharacterBase character, float duration)
    {
        character.PauseCharacter();
        yield return new WaitForSeconds(duration);
        character.ResumeCharacter();
        character.isParalyzed = false;
    }
}
