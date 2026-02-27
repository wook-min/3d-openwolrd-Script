using CharacterAction;
using UnityEngine;

namespace IObject
{
    // 들려질 수 있는 오브젝트 용
    public interface ICarryable
    {
        bool IsCarriable { get; }
        void OnPickedUp(IChara carrier);
        void OnDropped();
    }

    public interface IInteractable
    {
        bool IsInteractable { get; }
        void Interact(IChara interactor);
    }

    public interface ILockable
    {
        Transform LockPoint { get; } // 머리 가슴 약점 위치 중 한곳
        bool IsLockable { get; }
        
    }
}
