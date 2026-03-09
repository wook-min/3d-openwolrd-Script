using DG.Tweening;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PCMoveComponent : MonoBehaviour
{
    [Header("허브")]
    [SerializeField] PlayerComponent hub;

    [Header("회전 속도")]
    [SerializeField] float rotateSpeed = 360f;

    [Header("턴 각도")]
    [SerializeField] float turn90Angle = 80f;
    [SerializeField] float turn180Angle = 140f;

    public Vector3 MoveDir => moveDir;

    Transform cameraObject;
    Vector3 moveDir;

    bool isTurning = false;

    #region 생명주기
    private void Awake()
    {
        if (!NullCheck.TryGetInParent(gameObject, out hub)) return;

        hub.Agent.updatePosition = false;
        hub.Agent.updateRotation = false;
    }

    private void Start()
    {
        cameraObject = Camera.main.transform;
    }

    private void Update()
    {
        if (!hub.IsMoveable) return;
        if (isTurning) return;

        Vector2 input = hub.MoveInput;

        if (input.sqrMagnitude < 0.001f)
        {
            hub.Animator.SetIsMove(false);
            moveDir = Vector3.zero;
            return;
        }

        moveDir = GetCameraRelativeDir(input);

        HandleTurn(moveDir);
        SetAni(input);
    }

    private void OnAnimatorMove()
    {
        if (!hub.IsMoveable) return;
        if (isTurning) return;

        Transform trs = hub.transform;
        Vector3 delta = hub.Animator.Raw.deltaPosition;

        hub.Agent.Move(delta);
        trs.position = hub.Agent.nextPosition;
    }

    #endregion

    Vector3 GetCameraRelativeDir(Vector2 input)
    {
        Vector3 forward = cameraObject.forward;
        Vector3 right = cameraObject.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        return (forward * input.y + right * input.x).normalized;
    }

    void HandleTurn(Vector3 dir)
    {
        float angle = Vector3.SignedAngle(hub.transform.forward, dir, Vector3.up);
        float abs = Mathf.Abs(angle);

        if (hub.IsSprint)
        {
            if (abs > turn180Angle)
            {
                if (angle > 0)
                    hub.Animator.SetTurnBackR();
                else
                    hub.Animator.SetTurnBackL();
                    return;
            }
            else if (abs > turn90Angle)
            {
                if (angle > 0)
                    hub.Animator.SetTurnRight();
                else
                    hub.Animator.SetTurnLeft();
                return;
            }
        }

        Quaternion target = Quaternion.LookRotation(dir);

        if (angle > 60f)
        {
            isTurning = true;

            hub.transform.rotation = Quaternion.RotateTowards(
                hub.transform.rotation,
                target,
                rotateSpeed * 2f * Time.deltaTime);
        }
        else
        {
            isTurning = false;

            hub.transform.rotation = Quaternion.RotateTowards(
                hub.transform.rotation,
                target,
                rotateSpeed * Time.deltaTime);
        }

    }

    void SetAni(Vector2 input)
    {
        float magnitude = Mathf.Clamp01(input.magnitude);

        float moveValue = hub.IsSprint ? magnitude : magnitude * 0.5f;

        hub.Animator.SetMoveBlend(moveValue);
        hub.Animator.SetIsMove(true);
    }
}
