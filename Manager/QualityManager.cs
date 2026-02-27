using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class QualityManager : SingletonBase<QualityManager>
{
    [Header("볼륨 프리셋")]

    [SerializeField] private List<VolumeProfile> volumeList = new();

    protected override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        SettingsManager.Instance.OnQualityChanged += SetQuality;
        SettingsManager.Instance.OnBrightnessChanged += SetBrightness;
        SettingsManager.Instance.OnFPSChanged += SetFPS;
        SettingsManager.Instance.OnResolutionChanged += SetResolution;
        SettingsManager.Instance.OnWindowModeChanged += SetWindowMode;
    }

    private void OnDisable()
    {
        SettingsManager.Instance.OnQualityChanged -= SetQuality;
        SettingsManager.Instance.OnBrightnessChanged -= SetBrightness;
        SettingsManager.Instance.OnFPSChanged -= SetFPS;
        SettingsManager.Instance.OnResolutionChanged -= SetResolution;
        SettingsManager.Instance.OnWindowModeChanged -= SetWindowMode;
    }

    // 품질 조절 2 ~ 5 순서대로 low ~ ultra
    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index, true);  
        DebugLogger.Log("[QualityManager] 품질 변경 완료");
    }

    // 밝기 조절 0.5f ~ 2.0f 사이
    public void SetBrightness(float value)
    {
        float ev = Mathf.Log(value, 2f);

        int index = Mathf.Clamp
            (SettingsManager.Instance.CurrentSettings.qualityIndex - 2, 0, volumeList.Count - 1);

        if (volumeList[index].TryGet(out ColorAdjustments colorAd))
        {
            colorAd.postExposure.Override(ev);
            DebugLogger.Log("[QualityManager] 밝기 변경 완료");
        }
    }

    // 숫자로 바로 설정 30, 60, 120, -1(전체모드), 120 이상은 vsync 해제
    public void SetFPS(int index)
    {
        int fps;
        switch(index)
        {
            case 0:
                fps = 30;
                break;
            case 1:
                fps = 60;
                break;
            case 2:
                fps = 120;
                break;
            case 3:
                fps = -1;
                break;
            default:
                fps = 60;
                break;
        }

        Application.targetFrameRate = fps;

        if (fps >= 100)
        {
            QualitySettings.vSyncCount = 0;
        }

        DebugLogger.Log("[QualityManager] 프레임 제한 변경 완료");
    }

    // 0 ~ 5까지 순서대로 fhd, qhd, uhd, fhd+, qhd+, uhd+
    public void SetResolution(int index)
    {
        int w;
        int h;
        switch (index)
        {
            case 0:
                w = 1920; h = 1080;
                break;
            case 1:
                w = 2560; h = 1440;
                break;
            case 2:
                w = 3840; h = 2160; 
                break;
            case 3:
                w = 2560; h = 1080;
                break;
            case 4:
                w = 3440; h = 1440;
                break;
            case 5:
                w = 5120; h = 2160;
                break;
            default:
                w = 1920; h = 1080;
                break;
        }

        Screen.SetResolution(w, h, Screen.fullScreenMode, Screen.currentResolution.refreshRateRatio);
        DebugLogger.Log("[QualityManager] 해상도 변경 완료");
    }

    // 0 ~ 2까지 순서대로 창모드, 테두리없는, 전체모드
    public void SetWindowMode(int index)
    {
        FullScreenMode mode;

        switch (index)
        {
            case 0:
                mode = FullScreenMode.Windowed;
                break;
            case 1:
                mode = FullScreenMode.FullScreenWindow;
                break;
            case 2:
                mode = FullScreenMode.ExclusiveFullScreen;
                break;
            default:
                mode = FullScreenMode.FullScreenWindow;
                break;
        }

        Screen.fullScreenMode = mode;
        DebugLogger.Log("[QualityManager] 창모드 변경 완료");
    }

    public void SetFOV(float value)
    {
        Camera.main.fieldOfView = value;
        DebugLogger.Log("[QualityManager] 시야각 변경 완료");
    }
}
