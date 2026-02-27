using System;
using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IArrowReactive, IBombReactive
{
    [Header("각종 컴포넌트")]
    public CharacterStatData baseStatData;
    protected CharacterStat runtimeStat;
    public CharacterStat RuntimeStat => runtimeStat;
    protected AnimatorComponent animator;
    protected HealthComponent healthComponent;
    protected SkillComponent skillComponent;
    public AnimatorComponent Animator => animator;
    protected Rigidbody rb;
    public Rigidbody RB => rb;
    public StatusEffectComponent statusComponent { get; private set; }


    public ElementWeaknessSystem ElementWeaknessSystem { get; private set; }


    [Header("FSM용 인자")]
    public FSMManager fsmManager;
    public FSMState currentFSMState { get; private set; }
    public FSMState previousState { get; private set; }
    public CharacterBase TargetPlayer { get; private set; }

    public Transform FirePoint => transform;
    

    public Vector3Int currentMapPosition { get; private set; }
    
    public bool isInvinCible { get; private set; } = false;
    private float invincibleEndTime = 0f;

    // 마비 상태 체크용
    public bool isParalyzed = false;
    public bool IsPlayer => fsmManager == null;

    // 스킬 침묵 체크용
    public bool isSilence = false;

    [SerializeField] public Transform FootPoint; // 플레이어 바닥위치(오른발)

    protected virtual void Awake()
    {
        runtimeStat = new CharacterStat(baseStatData);
        healthComponent = GetComponent<HealthComponent>();
        skillComponent = GetComponent<SkillComponent>();
        animator = GetComponent<AnimatorComponent>();
        ElementWeaknessSystem = new ElementWeaknessSystem();
        rb = GetComponent<Rigidbody>();
        statusComponent = GetComponent<StatusEffectComponent>();


        fsmManager = GetComponent<FSMManager>();
        if (fsmManager != null)
        {
            fsmManager.Init(this);
            currentFSMState = fsmManager.currentFSMState;
            previousState = fsmManager.previousState;
            TargetPlayer = fsmManager.player;
        }
        isParalyzed = false;
        isSilence = false;

        healthComponent.OnHPZero += HandleDeath;

    }

    private void OnEnable()
    {
        isInvinCible = false;
        isParalyzed = false;
        isSilence = false;
        invincibleEndTime = 0f;
    }

    public void SetInvincible(bool set)
    {
        isInvinCible = set;
    }

    public void SetInvincible(float duration)
    {
        isInvinCible = true;
        invincibleEndTime = Time.time + duration;
        OnInvincibleStart();
    }

    // 무적 시간 끝났을 때 추가 연출(이펙트, 사운드, hud 효과 등을 넣으세요)
    protected virtual void OnInvincibleStart() { }
    protected virtual void OnInvincibleEnd() { }

    protected virtual void Update()
    {
        currentFSMState?.OnUpdate();

        if (isInvinCible && Time.time >= invincibleEndTime)
        {
            isInvinCible = false;
            OnInvincibleEnd();
        }
    }

    public float CurrentHP => healthComponent.CurrentHP;
    public float MaxHP => runtimeStat.MaxHP;
    public bool IsDead => healthComponent.IsDead;

    // 스탯 읽기 함수
    public virtual float GetDefense() => runtimeStat?.Defense ?? 1f;
    public virtual float GetAttackPower() => runtimeStat?.AttackPower ?? 0f;
    public virtual float GetCriticalChance() => runtimeStat?.CriticalChance ?? 0f;
    public virtual float GetCriticalDamage() => runtimeStat?.CriticalDamage ?? 0f;
    public virtual float GetSpeed() => runtimeStat?.RunSpeed ?? 1f;
    public virtual float GetDetectRange() => runtimeStat?.DetectRange ?? 1f;
    public virtual float GetSkillCooldown(int index)
    {
        var skill = runtimeStat.GetSkill(index);
        return skill != null ? skill.cooldown : 0f;
    }
    public virtual float GetSkillDistance(int index)
    {
        var projectile = runtimeStat.GetProjectileForSkill(index);
        return projectile != null ? projectile.maxDistance : 0f;
    }

    public void ReceiveElement(ElementType element)
    {
        if (TryGetComponent(out StatusEffectComponent SEC))
        {
            SEC.ApplyElement(element);
        }
    }

    public virtual void TakeDamage(float amount)
    {
        if (isInvinCible) return;

        healthComponent.TakeDamage(amount);
    }

    public float CalculateDamage(DamageData data)
    {
        float finalDamage = data.amount;

        // 방어력 고려
        if (!data.ignoreDefense)
        {
            float att = data.attacker?.GetAttackPower() ?? data.amount;
            float def = Mathf.Max(1f, this.GetDefense());

            float ratio = Mathf.Max(att / def, 0.01f);

            float logFactor = Mathf.Log10(ratio) * 10f + 10f;
            logFactor = Mathf.Max(logFactor, 1f);
            float rng = UnityEngine.Random.Range(0.8f, 1.2f);
            finalDamage = att * logFactor * rng;
        }

        if (data.attacker != null && (
            (data.sourceType == DamageSourceType.Melee) ||
            (data.sourceType == DamageSourceType.Ranged) ||
            (data.sourceType == DamageSourceType.Magic)))
        {
            bool isCrit = UnityEngine.Random.value <= data.attacker.GetCriticalChance();
            if (isCrit)
            {
                finalDamage *= data.attacker.GetCriticalDamage();
                DebugLogger.Log("Critical Hit!");
            }
        }

        finalDamage = Mathf.Max(1f, finalDamage);

        return finalDamage;
    }

    protected virtual void HandleDeath()
    {
        // TODO: 공통 사망 처리하기
        // animator.Play("Death");
        fsmManager?.StopFSM();
    }



    public virtual void UseSkill(int index, Vector3 target, Action onFinished)
    {
        skillComponent.TryUseSkill(index, target, onFinished);
    }

    public void ModifyMaxHP(float amount)
    {
        runtimeStat.MaxHP += amount;
        DebugLogger.Log($"[CharacterBase] MaxHP 증가 : {runtimeStat.MaxHP}");

        healthComponent.ClampHP();
    }

    public virtual void OnSkillFinished()
    {
        // 몬스터면 fsm 상태 변화
        // 플레이어면 메카님 변화
    }

    public void ChangeFSMState(FSMState newState)
    {
        fsmManager.ChangeFSMState(newState);
    }

    public void BackupFSM()
    {
        fsmManager.BackupFSM();
    }

    public void RestorePreviousState()
    {
        fsmManager.RestorePreviousState();
    }


    // 캐릭터 정지 및 재개 함수 (플레이어는 플레이어무브먼트 스크립트로, 적은 fsm으로 관리)
    public virtual void PauseCharacter() { }

    public virtual void ResumeCharacter() { }

    public void OnArrowHit(DamageData data)
    {
        if (!ElementWeaknessSystem.IsImmuneTo(data.element))
        {
            var damage = CalculateDamage(data);
            TakeDamage(damage);
        }

        statusComponent.AddGauge(data.element);
    }

    public void OnBombHit(DamageData data)
    {
        if (!ElementWeaknessSystem.IsImmuneTo(data.element))
        {
            var damage = CalculateDamage(data);
            TakeDamage(damage);
        }

        statusComponent.AddGauge(data.element);
    }
}
