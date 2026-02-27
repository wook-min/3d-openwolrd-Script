using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;

public class GimmickWheelUI : MonoBehaviour
{
    public static GimmickWheelUI Instance { get; private set; }

    // 고정된 ui 상에서 해당을 lock 해두고, 기믹 키를 얻을 때마다 해금하는 함수를 호출하는 형식
    // 마우스 위치에 따라 선택할 기믹이 정해지며, 클릭하면 확정

    // 다섯가지 원형 슬롯
    // 선택받으면 가장자리에 옅게 불빛으로 선택됨을 표시 << OnUp 이벤트로 처리?
    // 버튼? 하지만 방향만 맞으면 해당 항목이 선택되게 처리.
    // 기본적으로 비활성화 상태. 장비를 얻어야 언락 (GimmickKey나 딕셔너리 find로 처리하기)
    // 언락된 방향은 선택되지 못하게 하고, 그럴 경우 기존 선택된 객체가 유지되게 처리하기.

    // 전체 오브젝트
    [SerializeField] private GameObject wholePannel;
    // ui 활성화 이미지 비활성화 rgbg (0,0,0,230) 활성화 ()
    [SerializeField] private Image[] uiActive;
    // 이미지 선택시 살짝 커졌다 작아졌다 함
    [SerializeField] private Image[] uiImages;
    // 기믹 장비 이미지
    [SerializeField] private Image[] gimmickEquipment;

    private bool[] gimmickOwned = new bool[5];
    // 현재 선택중인 인덱스
    private int currentIndex = -1;
    private int currentActiveIndex = -1;

    // 배경 색깔입니다.
    [SerializeField] private Color BGcolor = new Color(56f/255f, 56f/255f, 56f/255f, 1);
    // 활성화 되는 작은 이미지 색깔입니다
    [SerializeField] private Color ActiveColor = new Color(221f/255f, 202f/255f, 194f/255f, 1);
    // 비활성화 되는 작은 이미지 색깔입니다.
    [SerializeField] private Color NonActiveColor = new Color(0, 0, 0, 230f/255f);

    [SerializeField] private RectTransform wheelCenter;
    private Vector2 centerScreenPos;

    // 0 : FireAmulet
    // 1 : IceScuba
    // 2 : ThunderBoots
    // 3 : WindSuit
    // 4 : GroundDrill

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        for (int i = 0; i < uiImages.Length; i++)
        {
            uiImages[i].color = new Color(1, 1, 1, 0.3f);
            uiImages[i].raycastTarget = false;
        }

        for (int i = 0; i < uiActive.Length; i++)
        {
            uiActive[i].color = new Color(1, 1, 1, 0.3f);
            uiActive[i].raycastTarget = false;
        }
    }

    private void OnEnable()
    {
        centerScreenPos = RectTransformUtility.WorldToScreenPoint(null, wheelCenter.position);
    }

    private void Update()
    {
        int index = CalculateAngle();

        HighlightSlot(index);

        if (Input.GetMouseButtonDown(0))
        {
            SelectGimmick(index);
        }
    }

    public void UnlockGimmick(int index)
    {
        gimmickOwned[index] = true;
        uiImages[index].color = BGcolor;
        uiActive[index].color = NonActiveColor;
        uiImages[index].raycastTarget = true;
    }

    private int CalculateAngle()
    {
        // 마우스 위치 - 휠 중심
        Vector2 dir = (Vector2)Input.mousePosition - (Vector2)wheelCenter.position;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // 시계방향으로 변환
        float offset = 225f;
        angle = (angle - offset + 360f) % 360f;

        // Index 계산 (0~uiImages.Length-1)
        int index = Mathf.FloorToInt(angle / (360f / uiImages.Length)) % uiImages.Length;

        return index;
    }

    private void HighlightSlot(int newIndex)
    {
        if (newIndex < 0 || newIndex >= uiImages.Length) return;
        if (currentIndex == newIndex) return;
        if (gimmickOwned[newIndex] == false) return;

        if (currentIndex >= 0)
            uiImages[currentIndex].transform.localScale = Vector3.one;

        uiImages[newIndex].transform.localScale = Vector3.one * 1.2f;

        currentIndex = newIndex;
    }

    public void SelectGimmick(int newIndex)
    {
        if (newIndex < 0 || newIndex >= uiActive.Length) return;
        if (!gimmickOwned[newIndex]) return;
        if (currentActiveIndex == newIndex) return;

        if (currentActiveIndex >= 0)
        {
            uiActive[currentActiveIndex].color = NonActiveColor;
        }
        
        uiActive[newIndex].color = ActiveColor;

        currentActiveIndex = newIndex;

        // TODO: 기믹매니저에서 장비 전환 함수 호출하기.
        GimmickKey key = (GimmickKey)newIndex;
        GimmickManager.Instance.Equip(key);
    }

    public void Show() => wholePannel.SetActive(true);
    public void Hide() => wholePannel.SetActive(false);
}
