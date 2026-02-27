using UnityEngine;

// 마비된 상태입니다. 공격, 이동이 불가능해집니다.
public class StunState : FSMState
{
    private float stunDuration;
    private float elapsedTime;


    public StunState(CharacterBase owner, float stunDuration) : base(owner)
    {
        this.stunDuration = stunDuration;
        owner.fsmManager.SetFSMState(this);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        elapsedTime = 0f;
        owner.isParalyzed = true;

        owner.BackupFSM();

        // TODO: 임의로 설정해놓은 스턴 애니메이션 메카님입니다. 메카님 작성 후 수정하세요.
       //  owner.Animator.SetTrigger("Stun");

        owner.PauseCharacter();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        elapsedTime += Time.deltaTime;
        if (elapsedTime >= stunDuration)
        {
            owner.isParalyzed = false;
            owner.ResumeCharacter();

            owner.RestorePreviousState();
        }
    }

    public override void OnExit()
    {
        base.OnExit();
        owner.isParalyzed = false;
        owner.ResumeCharacter();
    }
}
