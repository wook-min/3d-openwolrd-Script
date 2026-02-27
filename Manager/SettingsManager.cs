using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;



public class SettingsManager : SingletonBase<SettingsManager>
{

    #region 각종 변수들
    public SaveSettings CurrentSettings { get; private set; }

    private string settingsPath => Path.Combine(Application.persistentDataPath,
        "SaveSettings.json");

    // 각종 매니저로 구독할 이벤트들입니다.
    public event Action<float> OnMasterVolumeChanged;       // 볼륨
    public event Action<float> OnBGMVolumeChanged;
    public event Action<float> OnSFXVolumeChanged;
    public event Action<float> OnUIVolumeChanged;
    
    public event Action<LanguageCode> OnLanguageChanged;    // 사용 언어

    public event Action<float> OnMouseSensitivityChanged;   // 마우스 민감도
    public event Action<int> OnQualityChanged;              // 품질 변경
    public event Action<float> OnBrightnessChanged;         // 밝기 변경
    public event Action<int> OnFPSChanged;                  // 프레임 변경
    public event Action<int> OnWindowModeChanged;           // 창모드 변경
    public event Action<float> OnFoVChanged;                // 시야각 변경

    public event Action<int> OnResolutionChanged;           // 해상도

    public event Action<bool> OnAutoSaveChanged;            // 자동 세이브 유무
    public event Action<bool> OnAutoTooltipChanged;         // 툴팁 활성화 유무

    #endregion

    #region 생명주기

    protected override void Awake()
    {
        if (CurrentSettings == null)
            CurrentSettings = new SaveSettings();

        LoadSettings();
        CurrentSettings.ClampValues();
    }

    #endregion

    public void LoadSettings()
    {
        if (File.Exists(settingsPath))
        {
            string json = File.ReadAllText(settingsPath);
            CurrentSettings = JsonUtility.FromJson<SaveSettings>(json);

            List<string> keyID = new();
            List<string> keyCode = new();

            if (KeyboardManager.Instance != null)
            {
                var dict = CurrentSettings.ToDictionary();

                KeyboardManager.Instance.SetAllKey(dict.Keys.ToList(), dict.Values.ToList());
            }

            
            LanguageManager.ApplyLanguage(CurrentSettings.language);
            SoundManager.Instance.ApplyVolume(CurrentSettings.masterVolume,CurrentSettings.bgmVolume,
                CurrentSettings.sfxVolume, CurrentSettings.uiVolume);
            QualityManager.Instance.SetQuality(CurrentSettings.qualityIndex);
            QualityManager.Instance.SetResolution(CurrentSettings.resolutionIndex);
            QualityManager.Instance.SetWindowMode(CurrentSettings.windowModeIndex);
            QualityManager.Instance.SetFPS(CurrentSettings.fpsIndex);
            QualityManager.Instance.SetFOV(CurrentSettings.fovValue);
            QualityManager.Instance.SetBrightness(CurrentSettings.brightnessValue);
            DebugLogger.Log("[SettingManager] Load Setting");
        }
        else
        {
            CurrentSettings = new SaveSettings();
            SaveSettings();
            DebugLogger.Log("[SettingManager] Create New Setting");
        }
    }

    public void SaveSettings()
    {
        if (KeyboardManager.Instance != null)
        {
            CurrentSettings.FromDictionary(KeyboardManager.Instance.GetKeyStringMap());
        }

        string json = JsonUtility.ToJson(CurrentSettings, true);
        File.WriteAllText(settingsPath, json);
        DebugLogger.Log("[SettingManager] Save Setting");
    }

    #region 설정 변경 함수들

    // 여기부터 설정 변경 함수들입니다.
    // 설정 변경은 일괄적으로 세팅 매니저가 하되, 세부적으로는 각각의 매니저가
    // 구독한 이벤트로 하도록 합니다.
    public void SetAutoSave(bool isOn)
    {
        if (CurrentSettings.autoSave == isOn)
            return;

        CurrentSettings.autoSave = isOn;
        OnAutoSaveChanged?.Invoke(isOn);
    }

    public void SetAutoTooltip(bool isOn)
    {
        if (CurrentSettings.autoTooltip == isOn)
            return;

        CurrentSettings.autoTooltip = isOn;
        OnAutoTooltipChanged?.Invoke(isOn);
    }

    public void SetResolutionIndex(int index)
    {
        if (CurrentSettings.resolutionIndex == index)
            return;

        CurrentSettings.resolutionIndex = index;
        OnResolutionChanged?.Invoke(index);
    }

    public void SetBrightness(float value)
    {
        if (Mathf.Abs(CurrentSettings.brightnessValue - value) < 0.01f)
            return;

        CurrentSettings.brightnessValue = value;
        OnBrightnessChanged?.Invoke(value);
    }

    public void SetMasterVolume(float volume)
    {
        if (Mathf.Abs(CurrentSettings.masterVolume - volume) < 0.01f)
            return;

        CurrentSettings.masterVolume = volume;
        OnMasterVolumeChanged?.Invoke(volume);
    }

    public void SetBGMVolume(float volume)
    {
        if (Mathf.Abs(CurrentSettings.bgmVolume - volume) < 0.01f)
            return;

        CurrentSettings.bgmVolume = volume;
        OnBGMVolumeChanged?.Invoke(volume);
    }

    public void SetSFXVolume(float volume)
    {
        if (Mathf.Abs(CurrentSettings.sfxVolume - volume) < 0.01f)
            return;

        CurrentSettings.sfxVolume = volume;
        OnSFXVolumeChanged?.Invoke(volume);
    }

    public void SetUIVolume(float volume)
    {
        if (Mathf.Abs(CurrentSettings.uiVolume - volume) < 0.01f)
            return;

        CurrentSettings.uiVolume = volume;
        OnUIVolumeChanged?.Invoke(volume);
    }

    public void SetLanguage(LanguageCode langCode)
    {
        if (CurrentSettings.language == langCode)
        {
            return;
        }
        else
        {
            CurrentSettings.language = langCode;
            OnLanguageChanged?.Invoke(langCode);
        }
    }

    public void SetMouseSensitivity(float sensitivity)
    {
        if (Mathf.Abs(CurrentSettings.mouseSensitivity - sensitivity) < 0.01f)
            return;

        CurrentSettings.mouseSensitivity = sensitivity;
        OnMouseSensitivityChanged?.Invoke(sensitivity);
    }

    public void SetQuality(int index)
    {
        if (CurrentSettings.qualityIndex == index)
            return;

        CurrentSettings.qualityIndex = index;
        OnQualityChanged?.Invoke(index);
    }

    public void SetFPS(int index)
    {
        if (CurrentSettings.fpsIndex == index)
            return;

        CurrentSettings.fpsIndex = index;
        OnFPSChanged?.Invoke(index);
    }

    public void SetWindowMode(int index)
    {
        if (CurrentSettings.windowModeIndex == index)
            return;

        CurrentSettings.windowModeIndex = index;
        OnWindowModeChanged?.Invoke(index);
    }

    public void SetFov(float value)
    {
        if (Mathf.Abs(CurrentSettings.fovValue - value) < 0.01f)
            return;

        CurrentSettings.fovValue = value;
        OnFoVChanged?.Invoke(value);
    }

    #endregion


}