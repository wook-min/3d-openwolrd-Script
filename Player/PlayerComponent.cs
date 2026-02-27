using System.Collections;
using IPlayer;
using IObject;
using System;
using UnityEngine;

public class PlayerComponent : CharacterComponent, 
    IJump, ILockOn, IDodge, ICarrier
{

    public PCControls Controls { get; private set; }

    [Header("내부 컴포넌트")]
    [SerializeField] protected PlayerAnimator animator;
    [SerializeField] protected PCInputHandler handler;

    public PlayerAnimator Animator => animator;

    #region 생명주기 + 초기화

    protected override void Awake()
    {
        base.Awake();
        StartCoroutine(WaitInit());
    }

    private IEnumerator WaitInit()
    {

        if (!NullCheck.TryGetInChild(gameObject, out animator)) yield break;
        if (!NullCheck.TryGetInChild(gameObject, out handler)) yield break;
        Controls = new PCControls();

        yield return null;
    }

    private void OnEnable()
    {
        Controls.Enable();
        OnInputAdd();
    }

    private void OnDisable()
    {
        if (Controls != null)
            Controls.Disable();

        if (handler != null)
            OnInputRemove();
    }

    #endregion

    private void OnInputAdd()
    {
        handler.OnSprintPressed += SetSprint;
        handler.OnSprintExit += SetSprint;
    }

    private void OnInputRemove()
    {
        handler.OnSprintPressed -= SetSprint;
        handler.OnSprintExit -= SetSprint;
    }


    #region 스프린트 함수

    public bool IsSprint { get; private set; } = false;
    public void SetSprint()
    {
        IsSprint = !IsSprint;
    }

    #endregion

    #region ILockOn 인터페이스 구현 위임
    public bool IsLockOn { get; private set; } = false;

    public ILockable Target { get; private set; } = null;

    public void LockOn(ILockable target) => OnLockOn?.Invoke(target);
    public void LockOff() => OnLockOff?.Invoke();

    public void SetLockOn(bool value) => IsLockOn = value;
    public void SetTarget(ILockable target) => Target = target;
    public event Action<ILockable> OnLockOn;
    public event Action OnLockOff;

    #endregion

    #region IJump 인터페이스 구현

    public bool IsJumpable { get; private set; } = false;
    public void Jump() => OnJump?.Invoke();

    public void SetJumpable(bool value) => IsJumpable = value;
    public event Action OnJump;

    #endregion

    #region IDodge 인터페이스 구현
    public bool IsDodgeable { get; private set; } = false;
    public void Dodge() => OnDodge?.Invoke();

    public void SetDodgeable(bool value) => IsDodgeable = value;
    public event Action OnDodge;

    #endregion

    #region ICarrier 인터페이스 구현
    public bool IsCarrying { get; private set; } = false;
    public ICarryable currentCarry { get; private set; } = null;
    public void PickUp(ICarryable target) => OnPickUp?.Invoke(target);
    public void Drop() => OnDropEx?.Invoke();

    public void SetCarrying(bool value) => IsCarrying = value;
    public void SetCarryTarget(ICarryable target) => currentCarry = target;

    public event Action<ICarryable> OnPickUp;
    public event Action OnDropEx;

    #endregion

}
