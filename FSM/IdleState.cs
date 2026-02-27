using UnityEngine;

public class IdleState : FSMState
{
    private float idleTime;
    private float timer;
    private float detectRange;

    public IdleState(CharacterBase owner ,float idleTime = 2f) : base(owner)
    {
        this.idleTime = idleTime;
        this.detectRange = owner.GetDetectRange();
        owner.fsmManager.SetFSMState(this);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        timer = 0f;
        // owner.Animator.SetInteger("FSMSTATE", 0); // IDLE 애니메이션
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        timer += Time.deltaTime;

        float dist = Vector3.Distance(owner.transform.position, player.transform.position);
        if (dist <= detectRange)
        {
            owner.fsmManager.BackupFSM();
            owner.ChangeFSMState(new ChaseState(owner));
            return;
        }

        if (timer >= idleTime + Random.Range(0f, 3f))
        {
            owner.fsmManager.BackupFSM();
            owner.ChangeFSMState(new PatrolState(owner));
        }
    }
}
