using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using CharacterAction;
using System;

public abstract class CharacterComponent : MonoBehaviour,
    IChara, IInit,
    IMove, IAttack, IDamageable, IHeal
{
    public GameObject Owner { get; private set; }

    #region 공통 인자
    [field: Header("참조")]

    [field: SerializeField] protected CharacterStatData Data { get; private set; }
    protected CharacterStat stat;

    [Header("컴포넌트")]
    [SerializeField] protected ElementWeaknessSystem elementSystem;
    [SerializeField] protected StatusEffectComponent statusEffect;
    [SerializeField] protected NavMeshAgent agent;

    public CharacterStat Stat => stat;
    public ElementWeaknessSystem ElementSystem => elementSystem;
    public NavMeshAgent Agent => agent;

    #endregion

    protected virtual void Awake()
    {
        StartCoroutine(WaitInit());
    }

    private IEnumerator WaitInit()
    {
        Owner = gameObject;

        if (Data == null)
        {
            Debug.LogError($"[CharacterHub] {gameObject.name}에 CharacterStatData SO가 참조되지 않았습니다");
            yield break;
        }

        stat = new CharacterStat(Data);
        elementSystem = new ElementWeaknessSystem();

        if (!NullCheck.TryGetInChild(gameObject, out statusEffect)) yield break;
        if (!NullCheck.TryGetInChild(gameObject, out agent)) yield break;

        yield return null;
    }


    #region 인터페이스 위임
    // IChara
    public StatusEffectComponent GetStatus() => statusEffect;

    // IInit
    public bool IsInit { get; private set; } = false;
    public void Init() => OnInit?.Invoke();

    // IInit 하위 세팅 함수
    public void SetInit(bool value) => IsInit = value;
    public event Action OnInit;

    #region IMove 내용
    public bool IsMoveable { get; private set; } = true;
    public void Move(Vector3 dir)
    {
        MoveInput += dir;
    }

    // IMove 용 하부 세팅 함수
    public void SetMoveable(bool value) => IsMoveable = value;
    public Vector3 MoveInput { get; private set; } = Vector3.zero;
    #endregion



    // IAttack
    public bool IsAttackable { get; private set; } = true;
    public void Attack(int AttackType)
        => OnAttack?.Invoke(AttackType);

    // IAttack 하위 세팅 함수
    public void SetAttackable(bool value) => IsAttackable = value;
    public event Action<int> OnAttack;

    // IDamageable
    public bool IsDamageable { get; private set; } = true;
    public void TakeDamage(float amount) => OnTakeDamage?.Invoke(amount);

    // IDamageable 하위세팅 함수
    public void SetDamageable(bool value) => IsDamageable = value;
    public event Action<float> OnTakeDamage;

    // IHeal
    public bool IsHealable { get; private set; } = true;

    public void Heal(float amount) => OnHeal?.Invoke(amount);

    // IHeal 하위 세팅 함수
    public void SetHealable(bool value) => IsHealable = value;
    public event Action<float> OnHeal;

    #endregion
}
