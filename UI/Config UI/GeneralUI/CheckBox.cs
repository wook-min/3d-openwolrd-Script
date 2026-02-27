using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CheckBox : MonoBehaviour
{
    [Header("버튼")]
    [SerializeField] private Button applyButton;
    [SerializeField] private Button cancelButton;

    [Header("이벤트 추적용")]
    [SerializeField] private PointerClickEvent applyEvent;
    [SerializeField] private PointerClickEvent cancelEvent;

    [Header("누를 동안 활성화될 이미지")]
    [SerializeField] private Image isPressedImageApply;
    [SerializeField] private Image isPressedImageCancel;

    public event Action applyAction;
    public event Action cancelAction;

    private void OnEnable()
    {
        isPressedImageApply.gameObject.SetActive(false);
        isPressedImageCancel.gameObject.SetActive(false);

        applyButton.onClick.AddListener(() => applyAction?.Invoke());
        cancelButton.onClick.AddListener(() => cancelAction?.Invoke());

        applyEvent.OnClickChanged += OnClickApply;
        cancelEvent.OnClickChanged += OnClickCancel;
    }

    private void OnDisable()
    {
        applyButton.onClick.RemoveAllListeners();
        cancelButton.onClick.RemoveAllListeners();

        applyEvent.OnClickChanged -= OnClickApply;
        cancelEvent.OnClickChanged -= OnClickCancel;
    }

    public void OnClickApply(bool isOn)
    {
        if (isOn)
        {
            isPressedImageApply.gameObject.SetActive(true);
        }
        else
        {
            isPressedImageApply.gameObject.SetActive(false);
        }
    }

    public void OnClickCancel(bool isOn)
    {
        if (isOn)
        {
            isPressedImageCancel.gameObject.SetActive(true);
        }
        else
        {
            isPressedImageCancel.gameObject.SetActive(false);
        }
    }
}
