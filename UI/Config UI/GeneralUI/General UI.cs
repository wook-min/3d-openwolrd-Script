using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Config 탭 내의 General 탭을 총괄 관리하는 스크립트입니다.
/// </summary>
public class GeneralUI : MonoBehaviour
{
    [Header("오토 세이브, 툴팁 관련")]
    [SerializeField] private Toggle autoSaveToggle;
    [SerializeField] private Toggle autoTooltipToggle;
    private ToggleSwitch saveSwitch;
    private ToggleSwitch tooltipSwitch;

    [Header("언어 교체 관련")]
    [SerializeField] private ToggleGroupVisual languageChange; // 언어 교체 스크립트
    [SerializeField] private TextMeshProUGUI langaugeText;

    [Header("마우스 민감도 관련")]
    [SerializeField] private Slider mouseSenseSlider;
    [SerializeField] private TextLinkSlider tls;

    [Header("결정 버튼 관련")]
    [SerializeField] private ButtonClick confirmScript;

    [Header("설정 변경 저장체크 관련")]
    [SerializeField] private GameObject checkBox;
    [SerializeField] private CheckBox checkBoxScript;

    private bool isInit = false;
    public bool IsCheckBoxOpen => checkBox.activeSelf; // 활성화 시 다른 입력 잠금!

    [Header("기타 인자들")]
    [SerializeField] private TextChange textChange;
    private Dictionary<string, bool> saveDict = new();
    private Dictionary<string, bool> tempDict = new();
    
    private List<string> nameList = new();
    private float mouseSenseBar;
    private float mouseSenseTemp;
    private string saveName = "AutoSave";
    private string tooltipName = "AutoTooltip";
    private string krName = "LangaugeKR";
    private string erName = "LanguageER";

    private void Awake()
    {
        mouseSenseBar = 0f;
        isInit = false;

        saveSwitch = autoSaveToggle.GetComponent<ToggleSwitch>();
        tooltipSwitch = autoTooltipToggle.GetComponent<ToggleSwitch>();

        nameList.Clear();
        nameList.Add(saveName);
        nameList.Add(tooltipName);
        nameList.Add(krName);
        nameList.Add(erName);
    }

    private void Start()
    {
        StartCoroutine(DelayedLanguageInit());
    }

    private void OnEnable()
    {
        checkBox.SetActive(false);
        
        if (!isInit)
        {
            SettingsManager.Instance.OnLanguageChanged += ChangeTextLanguage;
            confirmScript.applyAction += ApplySetting;
            confirmScript.cancelAction += CancelSetting;
            checkBoxScript.applyAction += ApplySetting;
            checkBoxScript.cancelAction += CancelSetting;
            isInit = true;
            onEnableSetting();
        }

        
    }

    private void OnDestroy()
    {
        SettingsManager.Instance.OnLanguageChanged -= ChangeTextLanguage;
        confirmScript.applyAction -= ApplySetting;
        confirmScript.cancelAction -= CancelSetting;

        checkBoxScript.applyAction -= ApplySetting;
        checkBoxScript.cancelAction -= CancelSetting;
        isInit = false;
    }

    // 현재 토글 값에 따라 언어코드값을 리턴
    private LanguageCode GetCurrentLanguage()
    {
        if (languageChange.Pairs[0].toggle.isOn)
        {
            return LanguageCode.KR;
        }
        else if (languageChange.Pairs[1].toggle.isOn)
        {
            return LanguageCode.EN;
        }

        return LanguageCode.EN;
    }

    public void onEnableSetting()
    {
        autoSaveToggle.isOn = SettingsManager.Instance.CurrentSettings.autoSave;
        autoTooltipToggle.isOn = SettingsManager.Instance.CurrentSettings.autoTooltip;
        languageChange.ForceSetVisual((int)(SettingsManager.Instance.CurrentSettings.language));
        // ChangeTextLanguage(SettingsManager.Instance.CurrentSettings.language);
        mouseSenseSlider.value = SettingsManager.Instance.CurrentSettings.mouseSensitivity;
        tls.SliderToText();

        SaveCurrentSetting(saveDict);
    }


    public bool TryCloseTab()
    {
        if (Check())
        {
            checkBox.SetActive(true);
            return false;
        }
        return true;
    }

    public bool Check()
    {
        SaveCurrentSetting(tempDict, 0);
        bool isChange = false;

        for (int i = 0; i < nameList.Count; i++)
        {
            if (tempDict[nameList[i]] == saveDict[nameList[i]])
            {
                isChange = true;
                break;
            }
        }

        if (mouseSenseBar - mouseSenseTemp < 0.01f)
        {
            isChange = true;
        }

        return isChange;
    }

    private IEnumerator DelayedLanguageInit()
    {
        yield return null;
        yield return new WaitUntil(() => UILocalizeManager.Instance.IsReady);
        yield return new WaitUntil(() => textChange.IsReady);
        ChangeTextLanguage(SettingsManager.Instance.CurrentSettings.language);
    }

    public void ChangeTextLanguage(LanguageCode code)
    {
        textChange.ChangeLanguage(code);
    }


    // 현재 값 저장
    private void SaveCurrentSetting(Dictionary<string, bool> dict)
    {
        dict.Clear();
        dict.Add(saveName, autoSaveToggle.isOn);
        dict.Add(tooltipName, autoTooltipToggle.isOn);
        dict.Add(krName, languageChange.Pairs[0].toggle.isOn);
        dict.Add(erName, languageChange.Pairs[1].toggle.isOn);
        mouseSenseBar = mouseSenseSlider.value;
    }

    private void SaveCurrentSetting(Dictionary<string, bool> dict, int check)
    {
        dict.Clear();
        dict.Add(saveName, autoSaveToggle.isOn);
        dict.Add(tooltipName, autoTooltipToggle.isOn);
        dict.Add(krName, languageChange.Pairs[0].toggle.isOn);
        dict.Add(erName, languageChange.Pairs[1].toggle.isOn);
        mouseSenseTemp = mouseSenseSlider.value;
    }


    // 변경한 값들을 세팅 매니저에 저장하여 실제 함수들에 적용
    public void ApplySetting()
    {
        SettingsManager.Instance.SetAutoSave(autoSaveToggle.isOn);
        SettingsManager.Instance.SetAutoTooltip(autoTooltipToggle.isOn);

        SettingsManager.Instance.SetLanguage(GetCurrentLanguage());
        SettingsManager.Instance.SetMouseSensitivity(mouseSenseSlider.value);

        checkBox.SetActive(false);
        SaveCurrentSetting(saveDict);
    }

    // 캔슬 시 불러올 함수
    public void CancelSetting()
    {
        autoSaveToggle.isOn = saveDict[saveName];
        autoTooltipToggle.isOn = saveDict[tooltipName];
        if (saveDict[krName])
        {
            languageChange.SetToggle(0, true);
        }
        else if (saveDict[erName])
        {
            languageChange.SetToggle(1, true);
        }
        StartCoroutine(DelayRefresh());
        mouseSenseSlider.value = mouseSenseBar;

        checkBox.SetActive(false);
    }

    private IEnumerator DelayRefresh()
    {
        yield return null;
        languageChange.RefreshVisuals();
    }
    


}
