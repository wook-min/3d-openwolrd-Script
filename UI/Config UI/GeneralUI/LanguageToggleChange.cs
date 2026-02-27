using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class LanguageToggleChange : MonoBehaviour
{
    [Header("토글")]
    [SerializeField] private Toggle krToggle;
    [SerializeField] private Toggle erToggle;

    public Toggle KRToggle => krToggle;
    public Toggle ERToggle => erToggle;

    [Header("이미지")]
    [SerializeField] private Image KRImage;
    [SerializeField] private Image ERImage;

    private Color inActiveColor = new(0, 0, 0, 0.5f); // 비활성 상태 색깔
    private Color activeColor = new(1f, 227/225f, 126/225f, 1f);   // 활성 상태 색깔

    private void OnEnable()
    {
        krToggle.onValueChanged.AddListener(isOn => OnToggle(KRImage, (isOn)));
        erToggle.onValueChanged.AddListener(isOn => OnToggle(ERImage, (isOn)));
    }

    private void OnDisable()
    {
        krToggle.onValueChanged.RemoveAllListeners();
        erToggle.onValueChanged.RemoveAllListeners();
    }

    public void OnToggle(Image image, bool isOn)
    {
        image.color = isOn ? activeColor : inActiveColor;
    }

    public void SetKRToggle(bool isOn)
    {
        krToggle.isOn = isOn;
    }

    public void SetERToggle(bool isOn)
    {
        erToggle.isOn = isOn;
    }

    public void RefreshVisual()
    {
        OnToggle(KRImage, krToggle.isOn);
        OnToggle(ERImage, erToggle.isOn);
    }

    public void ForceSetLanguage(LanguageCode code)
    {
        // 이벤트 없이 강제 상태 세팅
        if (code == LanguageCode.KR)
        {
            krToggle.SetIsOnWithoutNotify(true);
            erToggle.SetIsOnWithoutNotify(false);
            OnToggle(KRImage, true);
            OnToggle(ERImage, false);
        }
        else if (code == LanguageCode.EN)
        {
            krToggle.SetIsOnWithoutNotify(false);
            erToggle.SetIsOnWithoutNotify(true);
            OnToggle(KRImage, false);
            OnToggle(ERImage, true);
        }
    }
}
