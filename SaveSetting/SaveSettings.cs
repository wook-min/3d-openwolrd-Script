using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class SaveSettings
{
    // 오토 세이브 여부 입니다.
    public bool autoSave = true;
    // 오토 툴팁 온오프입니다.
    public bool autoTooltip = true;
    // 해상도 프리셋 인덱스입니다. 0 ~ 5 
    public int resolutionIndex = 0;
    // 2 ~ 5 : Low ~ Ultra 기본은 High
    public int qualityIndex = 4;
    // 창모드 관련 0 : 창모드, 1 : 테두리없는 창모드 2: 풀스크린
    public int windowModeIndex = 1;
    // fps  30, 60, 120, 무제한 : -1
    public int fpsIndex = 1;
    // fov(시야각) 50 ~ 90, 디폴트 70;
    public float fovValue = 70;
    // Brightness 밝기 1.0기본 0.5 ~ 2.0 까지
    public float brightnessValue = 1.0f;
    public LanguageCode language = LanguageCode.KR;
    public float mouseSensitivity = 1.0f;
    public float masterVolume = 1.0f;
    public float bgmVolume = 1.0f;
    public float sfxVolume = 1.0f;
    public float uiVolume = 1.0f;


    // json은 딕셔너리를 읽지 못하므로 한번 감싸기
    public KeyBindingWrapper keyWrapper = new();


    // 외부 딕셔너리를 래퍼로 제작
    public void FromDictionary(Dictionary<string, string> dict)
    {
        keyWrapper.bindings.Clear();
        foreach (var kvp in dict)
        {
            keyWrapper.bindings.Add(new KeyBinding { id = kvp.Key, key = kvp.Value });
        }
    }

    // 가지고 있는 래퍼를 딕셔너리로 제작
    public Dictionary<string, string> ToDictionary()
    {
        var dict = new Dictionary<string, string>();
        foreach (var bind in keyWrapper.bindings)
        {
            dict[bind.id] = bind.key;
        }
        return dict;
    }

    public void ClampValues()
    {
        brightnessValue = Mathf.Clamp(brightnessValue, 0.5f, 2.0f);
        fovValue = Mathf.Clamp(fovValue, 50f, 90f);
        qualityIndex = Mathf.Clamp(qualityIndex, 2, 5);
        resolutionIndex = Mathf.Clamp(resolutionIndex, 0, 5);
        windowModeIndex = Mathf.Clamp(windowModeIndex, 0, 2);
        fpsIndex = Mathf.Clamp(fpsIndex, 0, 3);
    }
}
