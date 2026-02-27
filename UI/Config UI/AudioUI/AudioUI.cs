using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioUI : MonoBehaviour
{
    [Header("볼륨 슬라이더 리스트")]
    [SerializeField] private List<Slider> volumeList;

    [Header("볼륨 텍스트 링크 리스트")]
    [SerializeField] private List<TextLinkSlider> linkList;

    [Header("적용 취소")]
    [SerializeField] private ButtonClick confirm;
    [SerializeField] private GameObject checkBox;
    [SerializeField] private CheckBox checkBoxScript;

    [Header("언어 적용")]
    [SerializeField] private TextChange textChange;

    [Header("기타 인자 보관용")]
    private List<int> saveList = new();
    private List<int> tempList = new();

    public bool IsCheckBoxOpen => checkBox.activeSelf;
    private bool isInit = false;

    /* 0 : MasterVolume
     * 1 : BGMVolume
     * 2 : SFXVolume
     * 3 : UIVolume
     */

    #region 생체 주기
    private void OnEnable()
    {
        if (!isInit)
        {
            SettingsManager.Instance.OnLanguageChanged += ChangeText;
            confirm.applyAction += ApplySetting;
            confirm.cancelAction += CancelSetting;
            checkBoxScript.applyAction += ApplySetting;
            checkBoxScript.cancelAction += CancelSetting;
            StartCoroutine(OnEnableLoad());
            isInit = true;
        }
    }

    private void OnDestroy()
    {
        SettingsManager.Instance.OnLanguageChanged -= ChangeText;
        confirm.applyAction -= ApplySetting;
        confirm.cancelAction -= CancelSetting;
        checkBoxScript.applyAction -= ApplySetting;
        checkBoxScript.cancelAction -= CancelSetting;
    }
    #endregion

    // 첫 시작시에 세팅 매니저에서 수치를 받아와서 적용하는 함수입니다.
    private IEnumerator OnEnableLoad()
    {
        yield return new WaitUntil(() => SettingsManager.Instance != null
        && UILocalizeManager.Instance != null);

        yield return null;

        volumeList[0].value = SettingsManager.Instance.CurrentSettings.masterVolume;
        linkList[0].SliderToText();
        volumeList[1].value = SettingsManager.Instance.CurrentSettings.bgmVolume;
        linkList[1].SliderToText();
        volumeList[2].value = SettingsManager.Instance.CurrentSettings.sfxVolume;
        linkList[2].SliderToText();
        volumeList[3].value = SettingsManager.Instance.CurrentSettings.uiVolume;
        linkList[3].SliderToText();

        textChange.ChangeLanguage(SettingsManager.Instance.CurrentSettings.language);

        SaveList(saveList);
    }

    public void ChangeText(LanguageCode code)
    {
        textChange.ChangeLanguage(code);
    }

    #region 리스트 저장
    private void SaveList(List<int> list)
    {
        saveList.Clear();
        for (int i = 0; i < volumeList.Count; i++)
        {
            list.Add(Mathf.RoundToInt(Mathf.Clamp01(volumeList[i].value) * 100f));
        }
    }

    public void ApplySetting()
    {
        SettingsManager.Instance.SetMasterVolume(volumeList[0].value);
        SettingsManager.Instance.SetBGMVolume(volumeList[1].value);
        SettingsManager.Instance.SetSFXVolume(volumeList[2].value);
        SettingsManager.Instance.SetUIVolume(volumeList[3].value);

        SaveList(saveList);
    }

    public void CancelSetting()
    {
        for (int i = 0; i < volumeList.Count; i++)
        {
            volumeList[i].value = Mathf.Clamp01(saveList[i] / 100f);
        }
    }

    public bool TryChangeTab()
    {
        if (CompareList())
        {
            checkBox.SetActive(true);
            return false;
        }
        return true;
    }

    private bool CompareList()
    {
        bool check = false;
        SaveList(tempList);
        for (int i = 0; i < saveList.Count; i++)
        {
            if (Mathf.Abs(saveList[i] - tempList[i]) > 0.5f)
            {
                check = true;
                break;
            }
        }

        return check;
    }

    #endregion
}
