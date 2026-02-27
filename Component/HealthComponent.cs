using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private CharacterComponent hub;
    public float MaxHP { get; private set; }
    public float CurrentHP { get; private set; }

    public bool IsDead => CurrentHP <= 0f;

    private AnimatorComponent animator;
    public event Action OnHPZero;

    private void Awake()
    {
        animator = GetComponent<AnimatorComponent>();
        if (!NullCheck.TryGetInParent(gameObject, out hub)) return;
    }

    private void Start()
    {
         ClampHP();
    }

    public void ClampHP()
    {
        MaxHP = hub.Stat.MaxHP;
        CurrentHP = hub.Stat.MaxHP;
    }

    public void Heal(float amount)
    {
        CurrentHP = Mathf.Min(CurrentHP + amount, hub.Stat.MaxHP);
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        CurrentHP -= amount;
        DebugLogger.Log($"{gameObject.name} took {amount} damage!, HP : {CurrentHP}");

        if (CurrentHP <= 0)
            Die();
    }

    private void Die()
    {
        DebugLogger.Log($"{gameObject.name} Died!");
        OnHPZero?.Invoke();
        // 풀링 시 죽음 애니메이션 끝나고 리턴하기 위해 개별 몬스터 스크립트에서 이벤트 추가 구독
    }

    public CharacterBase GetCharacter()
    {
        return null;
    }

}
