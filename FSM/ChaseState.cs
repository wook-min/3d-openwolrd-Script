using UnityEngine;

public class ChaseState : FSMState
{
    [SerializeField] private float maxChaseTime = 10f;
    private float ChaseSpeed; // 애니메이션 속도와 맞아야 합니다.
    private float currentChaseTime;

    public ChaseState(CharacterBase owner) : base(owner)
    {
        this.ChaseSpeed = owner.GetSpeed();
        owner.fsmManager.SetFSMState(this);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        currentChaseTime = 0f;
        // owner.Animator.SetInteger("FSMSTATE", 1); // walk 애니메이션
    }

    public override void OnUpdate()
    {
        currentChaseTime += Time.deltaTime;
        float dist = Vector3.Distance(owner.transform.position, player.transform.position);

        owner.transform.position = Vector3.MoveTowards(owner.transform.position,
            player.transform.position, ChaseSpeed * Time.deltaTime);

        if (dist <= owner.GetSkillDistance(1)) // 원거리 공격이나 특수 스킬 우선적으로 체크
        {
            owner.ChangeFSMState(new AttackState(owner));
            return;
        }
        else if (dist <= owner.GetSkillDistance(0)) // 원거리 공격은 그 이후 체크
        {
            owner.ChangeFSMState(new AttackState(owner));
            return;
        }

        Vector3Int monsterMapPos = MapManager.Instance.WorldToMapPosition(owner.transform.position);

        if (currentChaseTime >= maxChaseTime)
        {
            // owner.ChangeFSMState(new ReturnState(owner, player));
            return;
        }
    }

    public override void OnExit()
    {
        base.OnExit();
        currentChaseTime = 0f;
    }
}
