using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour, IMovableController
{
    // 플레이어 움직임 관련 디폴트 키코드 기준
    // wasd >> 상하좌우 움직임
    // shift >> 

    // TODO: ui관련 게이지 관리가 필요합니다. 추후 추가.
    // TODO: 닷지 애니메이션 추가가 필요합니다. 일반 구르기와 전기장화 대쉬 버전 2개.

    private PlayerCharacter player;
    private Rigidbody playerRB;

    [Header("구르기 관련")]
    [SerializeField] private float dodgeDuration = 0.3f;
    [SerializeField] private float dodgeSpeed = 5f;
    private bool isDodging = false;

    [Header("기믹 구르기 관련")]
    [SerializeField] private float GimmickDodgeDuration = 0.1f;
    [SerializeField] private float GimmickDodgeSpeed = 15f;
    [SerializeField] private float StackRecoverTime = 5f;
    private int stack = 0;
    private int maxStack = 2;
    private float checkTime = 0f;
    private bool isGimmickActive = false;

    [Header("플레이어 움직임")]
    [SerializeField] private float moveSpeed = 3f;
    private bool movePause = false;
    private float movePauseTime = 0f;


    private void Awake()
    {
        player = GetComponent<PlayerCharacter>();
        playerRB = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        stack = 0;
        checkTime = 0f;
        movePause = false;
        movePauseTime = 0f;
        maxStack = 2;

        if (player.GimmickManager.HasGimmick(GimmickKey.ThunderBoots))
        {
            isGimmickActive = true;
        }
        else
        {
            isGimmickActive = false;
        }
    }

    public void ParalysisMovement(float duration)
    {
        movePauseTime += duration;
        movePause = true;
    }

    public void ResumeMovement()
    {
        movePause = false;
    }

    public void StopMovement()
    {
        movePause = true;
    }

    void Update()
    {
        if (stack < maxStack)
        {
            checkTime += Time.deltaTime;
        }

        if (checkTime >= StackRecoverTime)
        {
            if (stack >= maxStack) return;

            stack++;
            checkTime = 0;
        }

        if (movePause && movePauseTime > 0f)
        {
            movePauseTime -= Time.deltaTime;
            if (movePauseTime <= 0f)
            {
                movePause = false;
                movePauseTime = 0f;
            }
        }

        if (Input.GetKeyDown(KeyboardManager.Instance.GetKey
            (KeyboardManager.Dodge)))
        {
            if (isGimmickActive && stack > 0)
            {
                PlayGimmickDodge();
            }
            else
            {
                PlayDodge();
            }
        }
    }

    void FixedUpdate()
    {
        if (isDodging || movePause) return;

        Vector3 moveDir = GetMoveDirection();

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp
                (transform.rotation, targetRotation, 0.1f);
        }

        playerRB.MovePosition(playerRB.position
            + moveDir * moveSpeed * Time.fixedDeltaTime);
    }

    // 구르기 함수
    private void PlayDodge()
    {
        if (!isDodging)
        {
            // 구르기 초반 절반 시간은 무적
            player.SetInvincible(dodgeDuration / 2);
            StartCoroutine(DodgeCoroutine(dodgeDuration, dodgeSpeed));
        }
    }

    // 전기 장화 습득 시 활성화 되며, 최대 2개의 스택을 가지는 닷지.
    private void PlayGimmickDodge()
    {
        if (!isDodging && stack > 0 )
        {
            player.SetInvincible(GimmickDodgeDuration);
            stack--;
            StartCoroutine(DodgeCoroutine(GimmickDodgeDuration, GimmickDodgeSpeed));
        }
    }

    private IEnumerator DodgeCoroutine(float dodgeDuration, float dodgeSpeed)
    {
        isDodging = true;

        float timer = 0f;
        Vector3 direction = transform.forward;

        while (timer < dodgeDuration)
        {
            playerRB.MovePosition(playerRB.position +
                direction * dodgeSpeed * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }

        isDodging = false;
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyboardManager.Instance.GetKey(KeyboardManager.Up)))
            direction += Vector3.forward;
        if (Input.GetKey(KeyboardManager.Instance.GetKey(KeyboardManager.Down)))
            direction += Vector3.back;
        if (Input.GetKey(KeyboardManager.Instance.GetKey(KeyboardManager.Left)))
            direction += Vector3.left;
        if (Input.GetKey(KeyboardManager.Instance.GetKey(KeyboardManager.Right)))
            direction += Vector3.right;

        return direction.normalized;
    }
}
