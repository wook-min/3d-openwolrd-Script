using UnityEngine;

// 움찔거리는 마비 스테이트입니다.
public class FlinchState : FSMState
{
    private float flinchDuration = 0.2f;
    private float elapsedTime = 0f;

    public FlinchState(CharacterBase owner) : base(owner)
    {
        this.owner = owner;
    }

    public override void OnEnter()
    {
        owner.fsmManager.BackupFSM();
        base.OnEnter();
        // owner.Animator.SetTrigger("Flinch");
        owner.PauseCharacter();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= flinchDuration)
        {
            owner.isParalyzed = false;
            owner.ResumeCharacter();
            owner.RestorePreviousState();
        }
    }
}
