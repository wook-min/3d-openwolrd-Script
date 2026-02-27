using UnityEngine;

/// <summary>
/// 각 몬스터에 맞게 가능한 fsmState만 접근하게 하기(상속 받아서)
/// </summary>
public class MonsterActionFactory
{
    private CharacterBase owner;

    public MonsterActionFactory(MonsterBase owner)
    {
        this.owner = owner;
    }

    // 액션 id를 fsmState로 매칭
    public virtual FSMState CreateState(ActionID actionID)
    {
        switch (actionID)
        {
            case ActionID.Idle:
                return new IdleState(owner);
            case ActionID.MoveToPlayer:
                return new ChaseState(owner);

            default:
                return new IdleState(owner);
        }
    }
}

/// <summary>
/// GA용 액션 아이디, fsm과 연동
/// </summary>
public enum ActionID
{
    Idle,                     // 대기 상태
    MoveToPlayer,             // 플레이어에게 접근 (주로 근접 몬스터의 경우)
    PrepareAttack,            // 차징, 강화, 강력한 일격 준비
    BuffSelf,                 // 공격에 앞서, 플레이어의 약점 속성에 따른 버프 유무
                              // 즉, 유리한 경우에만 버프가 들어가게.  
    AttackMelee,              // 근접 공격
    AttackRange,              // 원거리 공격
    MoveToEnvironment,        // 지금 상태이상을 해결할 수 있는 요소로 이동
    AvoidElementArea,         // 속성 장판류를 회피하는 이동
    Stunned,                  // 기절 상태(스턴)
    Retreat,                  // 플레이어와 거리 벌리기
    Patrol,                   // 특정 지점을 순찰
    Wander,                   // 랜덤 이동(특히 몬스터에게 유리한 요소 근처를 찾아 이동)
    Cleanse,                  // 상태이상을 자체적 스킬로 해제
    InteractEnvironment,      // 상태요소를 직접적으로 이용(불속성 몬스터는 강제로 물과 만나
                              // 폭발을 일으켜 자폭 데미지를 주는 등)
    Dead                      // 죽음
}
