using IObject;
using System;
using UnityEngine;

public class PCLockOnAblility : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] PlayerComponent hub;
    [SerializeField] PCInputHandler inputHandler;

    [Header("범위 설정")]
    [SerializeField] float searchRadius = 10f;
    [SerializeField] LayerMask targetMask;

    private void Awake()
    {
        if (!NullCheck.TryGetInParent(gameObject, out hub)) return;
        if (!NullCheck.TryGet(gameObject, out inputHandler)) return;
    }

    private void OnEnable()
    {
        inputHandler.OnLockOnPressed += TryLockOn;
        hub.OnLockOn += HandleLockOn;
        hub.OnLockOff += HandleLockOff;
    }

    private void OnDisable()
    {
        inputHandler.OnLockOnPressed -= TryLockOn;
        hub.OnLockOn -= HandleLockOn;
        hub.OnLockOff -= HandleLockOff;
    }

    private void TryLockOn()
    {
        if (!hub.IsLockOn)
        {
            PressLockOn();
        }
        else
            hub.LockOff();
    }



    private void PressLockOn()
    {
        var result = Physics.OverlapSphere(hub.transform.position,
    searchRadius, targetMask);

        ILockable target = null;

        foreach (var r in result)
        {
            if (!r.TryGetComponent(out ILockable lockable)) continue;


        }

        if (target != null)
        {
            hub.LockOn(target);
        }
        else
        {
            // TODO: pc 방향을 카메라가 쳐다보고 있는 정면으로 처리
        }

    }

    private void HandleLockOn(ILockable target)
    {

    }

    private void HandleLockOff()
    {
        
    }


}
