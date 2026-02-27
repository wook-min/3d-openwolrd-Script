using UnityEngine;

namespace CharacterAction
{
    public interface IChara
    {
        StatusEffectComponent GetStatus();
    }

    public interface IInit
    {
        bool IsInit { get; }
        void Init();
    }

    public interface IMove
    {
        bool IsMoveable { get;}
        void Move(Vector3 dir);
    }

    public interface IAttack
    {
        bool IsAttackable { get;}
        void Attack(int AttackType);
    }

    public interface IDamageable
    {
        bool IsDamageable { get;}
        void TakeDamage(float amount);

    }

    public interface IHeal
    {
        bool IsHealable { get; }
        void Heal(float amount);
    }

}
