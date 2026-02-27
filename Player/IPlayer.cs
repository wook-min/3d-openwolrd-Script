using CharacterAction;
using IObject;
using UnityEngine;

namespace IPlayer
{
    public interface IDodge
    {
        bool IsDodgeable { get; }
        void Dodge();
    }

    public interface IJump
    {
        bool IsJumpable { get; }
        void Jump();
    }

    public interface ILockOn
    {
        bool IsLockOn { get; }
        ILockable Target { get; }
        void LockOn(ILockable target);
        void LockOff();
    }

    // 드는 쪽
    public interface ICarrier
    {
        bool IsCarrying { get; }
        ICarryable currentCarry { get; }
        void PickUp(ICarryable target);
        void Drop();
    }

    public interface IThrow
    {
        bool CanThrow { get; }
        IInteractable currentTarget { get; }
        void Throw(Vector3 direction);
    }

    public interface ITeleport
    {
        bool CanTeleport { get; }
        void TryTeleport(Vector3 destination);
    }

    public interface IInteractor
    {
        IInteractable currentTarget { get; }
        void TryInteract();
    }
}
