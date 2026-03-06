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

    [Header("무브 블렌더 thredshold")]
    [SerializeField] float walkTh = 0.5f;
    [SerializeField] float runTh = 1f;

    [Header("가감속 댐퍼")]
    [SerializeField] float accelTime = 0.08f;
    [SerializeField] float decelTime = 0.15f;

    [Header("걷기 달리기 애니 이동거리")]
    [SerializeField] float walkDistance = 2f;
    [SerializeField] float runDistance = 4f;

    [Header("회전 속도")]
    [SerializeField] float normalRotSpeed = 120f;
    [SerializeField] float lockOnRotSpeed = 720f;

    public Vector3 MoveDir => moveDir;

    Transform cameraObject;
    Vector3 moveDir;

    float walkSpeed = 0f;
    float runSpeed = 0f;

    float currentSpeed;
    GameObject player;

    float currentIntensity;
    float intensityVel;

    float prevTime = 0f;

    float norMoveBlend = 0f;
    float horMoveBlend = 0f;
    float verMoveBlend = 0f;

    float norVel;
    float horVel;
    float verVel;

    Vector2 prevInputDir;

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
        player = hub.Owner;
        walkSpeed = hub.Stat.WalkSpeed;
        runSpeed = hub.Stat.RunSpeed;
        currentSpeed = 0f;
    }

    private void Update()
    {
        if (!hub.IsMoveable) return;

        UpdateIntensity(hub.MoveInput);
        UpdateSpeed(hub.MoveInput);
        UpdateMoveInput(hub.MoveInput);
    }

    private void OnAnimatorMove()
    {
        if (!hub.IsMoveable) return;

        Transform trs = hub.transform;

        Vector3 delta = hub.Animator.Raw.deltaPosition;
        Vector3 nextPos = trs.position + new Vector3(delta.x, 0f, delta.z);

        nextPos.y = hub.Agent.nextPosition.y;

        trs.position = nextPos;

        hub.Agent.nextPosition = trs.position;
    }

    #endregion

    #region 움직임 관련

    private void UpdateIntensity(Vector2 inputDir)
    {
        float targetIntensity = 0f;

        if (inputDir.sqrMagnitude > 0.0001f)
            targetIntensity = hub.IsSprint ? runTh : walkTh;

        float smoothTime = targetIntensity > currentIntensity ?
            accelTime : decelTime;

        currentIntensity = Mathf.SmoothDamp(
            currentIntensity, targetIntensity, ref intensityVel, smoothTime);
    }

    private void UpdateSpeed(Vector2 inputDir)
    {
        bool hasInput = inputDir.sqrMagnitude > 0.0001f;

        float targetSpeed = 0f;

        if (hasInput)
            targetSpeed = hub.IsSprint ? runSpeed : walkSpeed;
        else
        {
            norVel = 0f;
            horVel = 0f;
            verVel = 0f;
        }

        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, 10f * Time.deltaTime);
    }

    private void UpdateMoveInput(Vector2 inputDir)
    {
        if (!hub.IsMoveable) return;

        SetPara(inputDir);
        rotateHandle(inputDir);
    }

    private void SetPara(Vector2 inputDir)
    {
        Vector2 dir = inputDir;

        if (dir.sqrMagnitude > 1f)
            dir.Normalize();

        bool hasInput = inputDir.sqrMagnitude > 0.001f;

        float magnitude = Mathf.Clamp01(inputDir.magnitude);
        float targetValue = 0f;

        if (hasInput)
            targetValue = hub.IsSprint ? magnitude * 1f : magnitude * 0.5f;


        float smoothTime = magnitude > 0.001f ? accelTime : decelTime;

        if (!hub.IsLockOn)
        {
            horMoveBlend = 0f;
            verMoveBlend = 0f;

            norMoveBlend = Mathf.SmoothDamp(
                 norMoveBlend,
                 targetValue,
                 ref norVel,
                 smoothTime);

            horMoveBlend = Mathf.SmoothDamp(
                horMoveBlend,
                dir.x * targetValue,
                ref horVel,
                smoothTime);

            hub.Animator.SetMoveBlend(norMoveBlend);
        }
        else
        {
            norMoveBlend = 0f;

            verMoveBlend = Mathf.SmoothDamp(
              verMoveBlend,
              dir.y * targetValue,
              ref verVel,
              smoothTime);

            hub.Animator.SetMoveBlend(horMoveBlend, verMoveBlend);
        }

        hub.Animator.SetIsMove(hasInput);

    }
    private void rotateHandle(Vector2 inputDir)
    {
        if (!hub.IsLockOn && inputDir.sqrMagnitude > 0.0001f)
        {
            Vector3 camForward = cameraObject.forward;
            Vector3 camRight = cameraObject.right;

            camForward.y = 0f;
            camRight.y = 0f;

            camForward.Normalize();
            camRight.Normalize();

            moveDir = camForward * inputDir.y + camRight * inputDir.x;

            if (moveDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir);

                hub.transform.rotation = Quaternion.RotateTowards(
                    hub.transform.rotation,
                    targetRot,
                    normalRotSpeed * Time.deltaTime);
            }

            
        }

        if (hub.IsLockOn && hub.Target != null)
        {
            Vector3 lookDir = hub.Target.LockPoint.transform.position - hub.transform.position;
            lookDir.y = 0f;

            moveDir = hub.transform.forward * inputDir.y
                + hub.transform.right * inputDir.x;

            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            hub.transform.rotation = Quaternion.RotateTowards(
                hub.transform.rotation, targetRot, lockOnRotSpeed * Time.deltaTime);

        }

        if (inputDir.sqrMagnitude <= 0.0001f)
            moveDir = Vector3.zero;
    }

    #endregion

}
