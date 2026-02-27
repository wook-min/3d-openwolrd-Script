using Unity.VisualScripting;
using UnityEngine;

public class BowGimmickBehavior : MonoBehaviour, IWeaponGimmickBehavior
{
    public WeaponGimmickKey WeaponGimmickKey => WeaponGimmickKey.Bow;

    private PlayerCharacter owner;
    private bool isDrawing = false; // 활 시위 당기는 상태
    private float drawStartTime;    // 활 시위 당긴 시간

    private bool isSwitchingArrow = false;              // 화살 ui on 유무
    [SerializeField] private GameObject arrowSelectUI;  // ui 오브젝트
    [SerializeField] private float slowTimeScale = 0.1f; // ui 사용중 느려질 시간

    [Header("발사 설정")]
    // ElementType 기준 0무속성 1불 2얼음 3전기 4바람 5땅
    [SerializeField] private ElementArrowDataSO[] arrowSOList;
    [SerializeField] private Transform arrowSpawnPoint;
    [SerializeField] private float minArrowForce = 5f;
    [SerializeField] private float maxArrowForce = 15f;
    [SerializeField] private float maxDrawTime = 1.5f;

    [Header("조준 UI & 카메라")]
    [SerializeField] private RectTransform aimMarkerUI;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float aimDistance = 15f;

    [Header("줌 설정")]
    [SerializeField] private float zoomFOV = 30f;
    [SerializeField] private float normalFOV = 60f;
    [SerializeField] private float zoomSpeed = 10f;

    private float currentForce;
    private bool isActive = false;

    private int currentIndex = 0;


    private void Update()
    {
        if (!isActive) return;

        HandleAimUI();
        HandleZoom();
    }

    public void OnEquip(PlayerCharacter owner)
    {
        this.owner = owner;

        owner.SetWeaponActive(false);
        owner.SetShieldActive(false);

        isActive = true;
        aimMarkerUI.gameObject.SetActive(false);
    }

    public void OnUse()
    {
        if (isSwitchingArrow)
        {
            HandleArrowSwitchInput();
            return;
        }

        if (Input.GetKeyDown(KeyboardManager.Instance.GetKey(KeyboardManager.TabKey)))
        {
            SwitchArrow();
            return;
        }

        // 좌클릭 하는 동안 시위을 당기며 힘이 증가
        if (Input.GetMouseButtonDown(0))
        {
            isDrawing = true;
            drawStartTime = Time.time;
        }

        // 좌클릭 해제시 발사
        if (isDrawing && Input.GetMouseButtonUp(0))
        {
            float releasTime = Time.time - drawStartTime;
            float powerRatio = Mathf.Clamp01(releasTime / maxDrawTime);
            float force = Mathf.Lerp(minArrowForce, maxArrowForce, powerRatio);
            FireArrow(force);
            isDrawing = false;
        }
    }

    public void OnUnequip()
    {
        owner.SetWeaponActive(true);
        owner.SetShieldActive(true);

        isActive = false;
        aimMarkerUI.gameObject.SetActive(false);
    }

    private void FireArrow(float force)
    {
        if (InventoryManager.Instance.Remove(arrowSOList[currentIndex].itemData, 1))
        {
            var obj = PoolManager.Instance.Get(arrowSOList[currentIndex].arrowPrefab);
            if (obj == null)
            {
                DebugLogger.Warn("[BowGimmickBehavior] Failed to get arrow from pool");
                return;
            }

            obj.transform.position = arrowSpawnPoint.position;
            obj.transform.rotation = arrowSpawnPoint.rotation;

            var rb = obj.GetComponent<Rigidbody>();
            var profile = obj.GetComponent<ProjectileProfileHolder>()?.profile;

            if (rb != null && profile != null)
            {
                rb.useGravity = true;

                Vector3 targetPos = GetTargetPosition();

                float adjustedForce = force / profile.sizeFactor;

                if (BallisticUtility.CalculateVelocity
                    (arrowSpawnPoint.position,
                    targetPos,
                    adjustedForce,
                    out Vector3 launchVelocity
                    ))
                {
                    rb.linearVelocity = launchVelocity;
                }
                else
                {
                    DebugLogger.Warn("[BowGimmickBehavior] 발사 벡터 계산 실패 : " +
                        "도달 불가능 거리");
                }
            }
        }
        else
        {
            DebugLogger.Warn("[BowGimmickBehavior] Not Enough Arrow");
            return;
        }
    }

    private Vector3 GetTargetPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            return hit.point;
        }

        return arrowSpawnPoint.position + arrowSpawnPoint.forward * 10f;
    }

    private void HandleAimUI()
    {
        if (!isDrawing)
        {
            aimMarkerUI.gameObject.SetActive(false);
            return;
        }

        currentForce = Mathf.Lerp(minArrowForce, maxArrowForce,
            Mathf.Clamp01((Time.time - drawStartTime) / maxDrawTime));

        if (BallisticUtility.CalculateVelocity(
            arrowSpawnPoint.position,
            arrowSpawnPoint.position + arrowSpawnPoint.forward * aimDistance,
            currentForce,
            out Vector3 launchVelocity
            ))
        {
            if (Physics.Raycast(arrowSpawnPoint.position, launchVelocity.normalized, 
                out RaycastHit hit, 100f))
            {
                Vector3 screenPos = mainCamera.WorldToScreenPoint(hit.point);
                aimMarkerUI.position = screenPos;
                aimMarkerUI.gameObject.SetActive(true);
            }
        }
    }

    private void HandleZoom()
    {
        float targetFOV = Input.GetMouseButton(1) ? zoomFOV : normalFOV;
        mainCamera.fieldOfView
        = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, Time.deltaTime * zoomSpeed);
    }

    private void SwitchArrow()
    {
        Time.timeScale = slowTimeScale;
        isSwitchingArrow = true;
        arrowSelectUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void HandleArrowSwitchInput()
    {
        // 방향 선택 처리
        Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 dir = (Vector2)Input.mousePosition - center;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        angle = (angle + 360f) % 360f;

        int index = Mathf.FloorToInt(angle / 60f);
        currentIndex = index;

        // HighlightArrowUI(index);
        // 화살 선택 ui를 제작하면 그 안에서 구현하세요

        if (Input.GetMouseButtonUp(0) || Input.GetKeyUp(KeyboardManager.Instance.GetKey
            (KeyboardManager.TabKey)))
        {
            ConfirmArrowSelection();
        }
    }

    private void ConfirmArrowSelection()
    {
        Time.timeScale = 1f;
        isSwitchingArrow = false;
        arrowSelectUI.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
