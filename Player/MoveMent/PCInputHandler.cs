using CharacterAction;
using System;
using System.Security;
using UnityEngine;

public class PCInputHandler : MonoBehaviour
{
    [Header("허브")]
    [SerializeField] PlayerComponent hub;


    #region 이벤트

    // 이동관련
    public event Action OnSprintPressed;
    public event Action OnSprintExit;
    public event Action OnDodgePressed;
    public event Action OnJumpPressed;
    public event Action OnLockOnPressed;

    // 상호작용 관련
    public event Action OnInteractPressed;
    public event Action OnHealPressed;

    // 기믹 장비 관련
    public event Action OnGUsePressded;
    public event Action OnGChangePressed;

    // 웨폰기믹 장비 관련
    public event Action OnWGUsePressed;
    public event Action OnWGChange;

    // ui키
    public event Action OnTabPressed;
    public event Action OnInvenPressed;
    public event Action OnQuestUIPressed;
    public event Action OnMiniMapPressed;
    public event Action OnCharaUIPressed;
    public event Action OnGimmickUIPressed;
    public event Action OnSettingUIPressed;


    #endregion

    #region 무브, 마우스 줌 입력값

    Vector2 moveInput;
    Vector2 mouseInput;
    public float Horizontal => moveInput.x;
    public float Vertical => moveInput.y;
    public float MoveAmount { get; private set; }

    public float MouseX => mouseInput.x;
    public float MouseY => mouseInput.y;

    public float zoom;

    #endregion

    private void Awake()
    {
        if (!NullCheck.TryGetInParent(gameObject, out hub)) return;
    }

    private void Start()
    {
        if (hub.Controls != null)
        {
            #region 이동관련

            hub.Controls.Player.Move.performed += ctx =>
            {
                moveInput = ctx.ReadValue<Vector2>();
                hub.Move(moveInput);
            };

            hub.Controls.Player.Move.canceled += ctx =>
            {
                moveInput = Vector2.zero;
                hub.Move(moveInput);
            };

            hub.Controls.Player.Sprint.performed += ctx =>
            OnSprintPressed?.Invoke();

            hub.Controls.Player.Sprint.canceled += ctx =>
            OnSprintExit?.Invoke();

            hub.Controls.Player.Dodge.performed += ctx =>
            OnDodgePressed?.Invoke();

            hub.Controls.Player.Jump.performed += ctx =>
            OnJumpPressed?.Invoke();

            #endregion

            #region 시야 관련

            hub.Controls.Player.Look.performed += ctx =>
            mouseInput = ctx.ReadValue<Vector2>();

            hub.Controls.Player.Look.canceled += ctx =>
            mouseInput = Vector2.zero;

            hub.Controls.Player.Zoom.performed += ctx =>
            zoom = ctx.ReadValue<float>();

            hub.Controls.Player.Zoom.canceled += ctx =>
            zoom = 0f;

            hub.Controls.Player.LockOn.performed += ctx =>
            OnLockOnPressed?.Invoke();

            #endregion

            #region 기믹 사용

            hub.Controls.Player.GimmickUse.performed += ctx =>
            OnGUsePressded?.Invoke();

            hub.Controls.Player.GimmickChange.performed += ctx =>
            OnGChangePressed?.Invoke();

            hub.Controls.Player.WeaponGimmickUse.performed += ctx =>
            OnWGUsePressed?.Invoke();

            hub.Controls.Player.WeaponGimmickChange.performed += ctx =>
            OnWGChange?.Invoke();

            #endregion

            #region 상호작용

            hub.Controls.Player.InteractionKey.performed += ctx =>
            OnInteractPressed?.Invoke();

            hub.Controls.Player.Heal.performed += ctx =>
            OnHealPressed?.Invoke();

            #endregion

            #region UI키

            hub.Controls.Player.TabKey.performed += ctx =>
            OnTabPressed?.Invoke();

            hub.Controls.Player.Inventory.performed += ctx =>
            OnInvenPressed?.Invoke();

            hub.Controls.Player.QuestUI.performed += ctx =>
            OnQuestUIPressed?.Invoke();

            hub.Controls.Player.MiniMap.performed += ctx =>
            OnMiniMapPressed?.Invoke();

            hub.Controls.Player.CharacterUI.performed += ctx =>
            OnCharaUIPressed?.Invoke();

            hub.Controls.Player.GimmickUI.performed += ctx =>
            OnGimmickUIPressed?.Invoke();

            hub.Controls.Player.SettingUI.performed += ctx =>
            OnSettingUIPressed?.Invoke();

            #endregion
        }
    }

    public void TickHandle(float delta)
    {
        MoveHandle(delta);
    }

    private void MoveHandle(float delta)
    {
        MoveAmount = Mathf.Clamp01(moveInput.magnitude);
    }
}
