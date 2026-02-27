using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayUI : MonoBehaviour
{
    [Header("품질(Quality)")]
    [SerializeField] private ToggleGroupVisual qualityGroup;

    [Header("해상도(Resolution)")]
    [SerializeField] private ToggleGroupVisual resolutionGroup;

    [Header("창모드(Screen)")]
    [SerializeField] private ToggleGroupVisual windowModeGroup;

    [Header("초당 프레임(FPS)")]
    [SerializeField] private ToggleGroupVisual fpsGroup;

    [Header("시야각(FoV)")]
    [SerializeField] private Slider fovSlider;
    [SerializeField] private TextLinkSlider fovLink;

    [Header("밝기(Brightness)")]
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TextLinkSlider brightnessLink;

    [Header("결정 버튼 관련")]
    [SerializeField] private ButtonClick confirmScript;

    [Header("설정 변경 저장체크 관련")]
    [SerializeField] private GameObject unsavedObject;
    [SerializeField] private CheckBox checkBox;

    [Header("페이지 변경")]
    [SerializeField] private CanvasGroup page1;
    [SerializeField] private CanvasGroup page2;
    [SerializeField] private ToggleGroupVisual pageToggle;

    [Header("언어 변경")]
    [SerializeField] private TextChange textChange;

    [Header("기타 인자들")]
    private Dictionary<string, ToggleGroupVisual> toggleDict = new();
    private Dictionary<string, Slider> sliderDict = new();
    private Dictionary<string, int> saveDict = new();
    private Dictionary<string, int> tempDict = new();

    public bool IsCheckBoxOpen => unsavedObject.activeSelf;
    private bool isInit = false;

    private string quality = "quality";
    private string resolution = "resolution";
    private string windowMode = "windowMode";
    private string fps = "fps";
    private string fov = "fov";
    private string brightness = "brightness";

    private void Awake()
    {
        AddDict();
    }

    private void Start()
    {
        
    }

    private void OnEnable()
    {
        unsavedObject.SetActive(false);
        pageToggle.GetFirstToggle().onValueChanged.AddListener(isOn => ChangePage(isOn));

        if (!isInit)
        {
            SettingsManager.Instance.OnLanguageChanged += ChangeTextLanguage;
            confirmScript.applyAction += ApplySetting;
            confirmScript.cancelAction += CancelSetting;
            checkBox.applyAction += ApplySetting;
            checkBox.cancelAction += CancelSetting;
            isInit = true;
            StartCoroutine((DelayLoadSetting()));
        }

        
    }

    private void OnDestroy()
    {
        SettingsManager.Instance.OnLanguageChanged -= ChangeTextLanguage;
        confirmScript.applyAction -= ApplySetting;
        confirmScript.cancelAction -= CancelSetting;
        checkBox.applyAction -= ApplySetting;
        checkBox.cancelAction -= CancelSetting;
        pageToggle.GetFirstToggle().onValueChanged.RemoveAllListeners();
        isInit = false;
    }

    #region 딕셔너리 저장
    private void AddDict()
    {
        toggleDict.Clear();
        toggleDict.Add(quality, qualityGroup);
        toggleDict.Add(resolution, resolutionGroup);
        toggleDict.Add(windowMode, windowModeGroup);
        toggleDict.Add(fps, fpsGroup);
        sliderDict.Clear();
        sliderDict.Add(fov, fovSlider);
        sliderDict.Add(brightness, brightnessSlider);
    }
    private void SaveDict()
    {
        saveDict.Clear();
        saveDict[quality] = toggleDict[quality].GetToggleActive();
        saveDict[resolution] = toggleDict[resolution].GetToggleActive();
        saveDict[windowMode] = toggleDict[windowMode].GetToggleActive();
        saveDict[fps] = toggleDict[fps].GetToggleActive();
        saveDict[fov] = (int)(sliderDict[fov].value * 100 % 100);
        saveDict[brightness] = (int)(sliderDict[brightness].value * 100 % 100);
    }

    private void SaveDictTemp()
    {
        tempDict.Clear();
        tempDict[quality] = toggleDict[quality].GetToggleActive();
        tempDict[resolution] = toggleDict[resolution].GetToggleActive();
        tempDict[windowMode] = toggleDict[windowMode].GetToggleActive();
        tempDict[fps] = toggleDict[fps].GetToggleActive();
        tempDict[fov] = (int)(sliderDict[fov].value * 100 % 100);
        tempDict[brightness] = (int)(sliderDict[brightness].value * 100 % 100);
    }
    #endregion

    // 세이브데이터 >> UI value
    public void LoadSetting()
    {
        qualityGroup.ForceSetVisual(SettingsManager.Instance.CurrentSettings.qualityIndex);
        resolutionGroup.ForceSetVisual(SettingsManager.Instance.CurrentSettings.resolutionIndex);
        windowModeGroup.ForceSetVisual(SettingsManager.Instance.CurrentSettings.windowModeIndex);
        fpsGroup.ForceSetVisual(SettingsManager.Instance.CurrentSettings.fpsIndex);
        fovSlider.value = InvertFoVSlider(
            SettingsManager.Instance.CurrentSettings.fovValue);
        fovLink.SliderToText();
        brightnessSlider.value = InvertBrightnessSlide(
            SettingsManager.Instance.CurrentSettings.brightnessValue);
        brightnessLink.SliderToText();
        pageToggle.ForceSetVisual(0);
        ChangePage(true);        
        StartCoroutine(DelayTextLoad());
    }

    private IEnumerator DelayTextLoad()
    {
        yield return new WaitUntil(() => UILocalizeManager.Instance.IsReady);
        yield return new WaitUntil(() => textChange.IsReady);
        ChangeTextLanguage(SettingsManager.Instance.CurrentSettings.language);
    }

    private IEnumerator DelayLoadSetting()
    {
        yield return new WaitUntil(() => SettingsManager.Instance != null &&
        QualityManager.Instance != null);
        yield return null;
        LoadSetting();
    }

    public void ChangeTextLanguage(LanguageCode code)
    {
        textChange.ChangeLanguage(code);
    }

    public void ApplySetting()
    {
        SettingsManager.Instance.SetQuality(qualityGroup.GetToggleActive() + 2);
        SettingsManager.Instance.SetResolutionIndex(resolutionGroup.GetToggleActive());
        SettingsManager.Instance.SetWindowMode(windowModeGroup.GetToggleActive());
        SettingsManager.Instance.SetFPS(fpsGroup.GetToggleActive());
        SettingsManager.Instance.SetFov(InvertFoV(sliderDict[fov].value));
        SettingsManager.Instance.SetBrightness(
            InvertBrightness(sliderDict[brightness].value));

        unsavedObject.SetActive(false);
        SaveDict();
    }

    public void CancelSetting()
    {
        qualityGroup.SetToggle(saveDict[quality], true);
        resolutionGroup.SetToggle(saveDict[resolution], true);
        windowModeGroup.SetToggle(saveDict[windowMode], true);
        fpsGroup.SetToggle(saveDict[fps], true);
        fovSlider.value = (float)saveDict[fov] / 100f;
        brightnessSlider.value = (float)saveDict[brightness] / 100f;

        unsavedObject.SetActive(false);
    }

    public bool TryCloseTab()
    {
        SaveDictTemp();
        if (CompareDict(tempDict, saveDict))
        {
            unsavedObject.SetActive(true);
            return false;
        }

        return true;
    }

    // 두 딕셔너리 비교
    private bool CompareDict(Dictionary<string, int> temp, Dictionary<string, int> save)
    {
        bool check = false;
        foreach (var tempPair in temp)
        {
            if (save.TryGetValue(tempPair.Key, out int value))
            {
                if(tempPair.Value != value)
                {
                    check = true;
                    break;
                }
            }
        }

        return check;
    }

    // 밝기 전환값(slider to value)
    private float InvertBrightness(float value)
    {
        // 0 ~ 1.0 >> 0.5 ~ 2.0
        float result = Mathf.Lerp(0.5f, 2.0f, value);
        return result;
    }
    // 시야각 전환값(slider to value)
    private float InvertFoV(float value)
    {
        // 0 ~ 1.0 >> 50 ~ 90
        float result = Mathf.Lerp(50f, 90f, value);
        return result;
    }
    // 밝기 전환값(value to Slider)
    private float InvertBrightnessSlide(float value)
    {
        // 0.5 ~ 2.0f >> 0 ~ 1.0
        float result = Mathf.InverseLerp(0.5f, 2f, value);

        return result;
    }
    // 시야각 전환값(value to Slider)
    private float InvertFoVSlider(float value)
    {
        // 50 ~ 90 >> 0 ~ 1.0
        float result = Mathf.InverseLerp(50f, 90f, value);
        return result;
    }

    // 페이지 전환 함수
    public void ChangePage(bool isOn)
    {
        if (isOn)
        {
            page1.alpha = 1;
            page1.interactable = true;
            page1.blocksRaycasts = true;

            page2.alpha = 0;
            page2.interactable = false;
            page2.blocksRaycasts = false;
        }
        else
        {
            page1.alpha = 0;
            page1.interactable = false;
            page1.blocksRaycasts = false;

            page2.alpha = 1;
            page2.interactable = true;
            page2.blocksRaycasts = true;
        }
    }


}
