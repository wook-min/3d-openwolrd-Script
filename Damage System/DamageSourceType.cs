using UnityEngine;

public enum DamageSourceType
{
    Melee,
    Ranged,
    Magic,
    Trap,
    Projectile,
    Explosion,
    StatusEffect,
    Environmental,
    Other,
}

//애니메이션이나 이펙트 연출을 출처에 따라 다르게 하기 위해

// 피해 처리 방식을 다르게 하기 위해 (예: 방어력은 근접/원거리만 감소 적용)

// 튜토리얼/퀘스트 트래킹에 쓸 수 있음 ("마법 데미지로 처치해라" 등)
