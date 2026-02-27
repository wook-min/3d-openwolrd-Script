using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 버튼 눌림 시 이미지 스왑 및 버튼 이벤트 활성화용 스크립트
/// </summary>
public class ButtonClick : MonoBehaviour
{
    [Header("버튼")]
    [SerializeField] private Button apply;
    [SerializeField] private Button cancle;

    [Header("버튼 클릭 이벤트 추적")]
    [SerializeField] private PointerClickEvent applyClick;
    [SerializeField] private PointerClickEvent cancleClick;

    [Header("이미지 변경용")]
    [SerializeField] private Image applyActive;
    [SerializeField] private Image applyInactive;
    [SerializeField] private Image cancleActive;
    [SerializeField] private Image cancleInactive;


    public event Action applyAction;
    public event Action cancelAction;

    private void OnEnable()
    {
        apply.onClick.AddListener(() => applyAction?.Invoke());
        cancle.onClick.AddListener(() => cancelAction?.Invoke());

        applyClick.OnClickChanged += ApplyImageChange;
        cancleClick.OnClickChanged += CancleImageChange;
    }

    private void OnDisable()
    {
        apply.onClick.RemoveAllListeners();
        cancle.onClick.RemoveAllListeners();

        applyClick.OnClickChanged -= ApplyImageChange;
        cancleClick.OnClickChanged -= CancleImageChange;
    }

    private void ApplyImageChange(bool isClick)
    {
        if (isClick)
        {
            applyActive.gameObject.SetActive(false);
            applyInactive.gameObject.SetActive(true);
        }
        else
        {
            applyInactive.gameObject.SetActive(false);
            applyActive.gameObject.SetActive(true);
        }
    }

    private void CancleImageChange(bool isClick)
    {
        if (isClick)
        {
            cancleActive.gameObject.SetActive(false);
            cancleInactive.gameObject.SetActive(true);
        }
        else
        {
            cancleInactive.gameObject.SetActive(false);
            cancleActive.gameObject.SetActive(true);
        }
    }
}
