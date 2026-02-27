using System;
using UnityEngine;

public class MonsterBase : CharacterBase
{
    [Header("몬스터 개체 속성")]
    public string monsterId;
    public MonsterData baseData;
    // 레벨의 경우 1 2 3 4 정도만 정해놓고, 1은 노말, 2는 레어, 3는 유니크 몬스터, 4는 레전
    public int level;

    [Header("몬스터 죽음 이벤트 SO")]
    [SerializeField] private GameEvent_String onMonsterDied;

    protected MonsterActionFactory actionFactory;

    protected override void Awake()
    {
        base.Awake();
        actionFactory = new MonsterActionFactory(this);
    }

    // 풀에서 호출 시 초기화 함수
    public virtual void Init(MonsterData data, int level, string instanceId = null) 
    {
        this.baseData = data;
        this.level = level;

        runtimeStat = new CharacterStat(data.baseStatData);

        runtimeStat.MaxHP *= data.hpMultiplier;
        runtimeStat.AttackPower *= data.attackMultiplier;
        runtimeStat.Defense *= data.defenseMultiplier;

        healthComponent.ClampHP();
    }

    #region GA AI용
    public IAiController AiController { get; private set; }

    public void SetAiController(IAiController controller)
    {
        AiController = controller;
    }

    // 환경 상태 제작
    // 거리, 현재 hp, 상태이상, 주변 환경요소를 추출
    protected EnvironmentState BuildEnvironmentState()
    {
        EnvironmentState result = new();

        return result;
    }

    protected virtual void TickAI()
    {
        if (AiController == null) return;

        var env = BuildEnvironmentState();
        int actionId = AiController.DecideAction(this, env);

        ApplyAction(actionId);
    }

    protected virtual void ApplyAction(int actionId)
    {
        FSMState state = actionFactory.CreateState((ActionID)actionId);
        ChangeFSMState(state);
    }
    #endregion

    #region 죽음 이벤트
    protected override void HandleDeath()
    {
        base.HandleDeath();

        if (onMonsterDied != null)
            onMonsterDied.Raise(monsterId);

        // 드롭 처리
        DropItem();
        // 잡다한 정리(코루틴, 이동, rigidbody 정지)
        CleanUp();
        // 풀로 despawn
        Despawn();
    }

    protected virtual void DropItem()
    {

    }

    protected virtual void CleanUp()
    {
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        StopAllCoroutines();
    }

    protected virtual void Despawn()
    {
        PoolManager.Instance.ReturnToPool(this.gameObject);
    }

    #endregion
}
