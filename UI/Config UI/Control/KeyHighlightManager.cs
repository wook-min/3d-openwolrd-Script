using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 키보드 이미지에서 현재 매핑된 키들을 하이라이트로 보여주는 스크립트입니다.
/// </summary>
public class KeyHighlightManager : MonoBehaviour
{
    [Header("이미지 색깔")]
    [SerializeField] private Color mappingColor = new Color();// 매핑된 색깔
    [SerializeField] private Color unMappingColor = new Color(0, 0, 0, 0);// 기본 색깔(매핑 안됨, 투명)
    [SerializeField] private Color duplicationColor = new Color();// 중복 색깔(빨간색)
    [SerializeField] private Color highlightColor = new Color();// 선택된 색깔(노란색)

    [Header("키보드 자판 딕셔너리")]
    [SerializeField] private List<Image> list;
    private Dictionary<KeyString, Image> fullKeyboardDict = new(); // 키보드 이미지들

    public bool IsInit { get; private set; } = false;


    public IEnumerator Init()
    {
        fullKeyboardDict.Clear();
        foreach (var image in list)
        {
            if (NameToKeyString(image.name) is not KeyString key)
            {
                DebugLogger.Error($"[KeyHighlightManager] {image.name} 변환 실패!");
                continue;
            }

            fullKeyboardDict.Add(key, image);
        }

        yield return null;

        IsInit = true;
    }

    public KeyString? NameToKeyString(string goName)
    {
        if (Enum.TryParse(goName, out KeyString key))
            return key;

        DebugLogger.Error($"[KeyHighlightManager] {goName} 변환 실패!");
        return null;
    }


    // 코드 중복은 여기서 고려할 필요가 없으므로, 오직 이미지만 관리하도록 한다.
    public void MappinKey(KeyString key)
    {
        if (fullKeyboardDict.TryGetValue(key, out var image))
        {
            image.color = mappingColor;
        }
        else
        {
            DebugLogger.Error($"[KeyHighlightManager] {key}가 키보드 딕셔너리에 존재하지 않음!");
            return;
        }
    }
    public void UnMappingKey(KeyString key)
    {
        if (fullKeyboardDict.TryGetValue(key, out var image))
        {
            image.color = unMappingColor;
        }
        else
        {
            DebugLogger.Error($"[KeyHighlightManager] {key}가 키보드 딕셔너리에 존재하지 않음!");
            return;
        }
    }

    public void HighlightKey(KeyString key)
    {
        if(fullKeyboardDict.TryGetValue(key, out var image))
        {
            image.color = highlightColor;
        }
        else
        {
            DebugLogger.Error($"[KeyHighlightManager] {key}가 키보드 딕셔너리에 존재하지 않음!");
            return;
        }
    }

    public void DuplicateKey(KeyString key)
    {
        if (fullKeyboardDict.TryGetValue(key, out var image))
        {
            image.color = duplicationColor;
        }
        else
        {
            DebugLogger.Error($"[KeyHighlightManager] {key}가 키보드 딕셔너리에 존재하지 않음!");
            return;
        }
    }
}