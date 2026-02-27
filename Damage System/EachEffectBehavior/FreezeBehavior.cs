using UnityEngine;

public class FreezeBehavior : StatusEffectBehaviorBase
{
    public FreezeBehavior()
    { effect = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Freeze); }

    // 빙결 상태는 지속 시간 동안 적을 빙결 시킵니다.

    public override void OnApply(CharacterBase character)
    {
        base.OnApply(character);

        character.Animator.Raw.speed = (0f);
        character.SetInvincible(StatusInfo.Freeze.duration);
        character.PauseCharacter();

        character.BackupFSM();
        character.ChangeFSMState(new StopState(character));
    }

    public override void OnTick(CharacterBase character) { }

    public override void OnExpire(CharacterBase character)
    {
        base.OnExpire(character);

        character.Animator.Raw.speed = (1f);
        character.ResumeCharacter();

        character.RestorePreviousState();
    }
}
