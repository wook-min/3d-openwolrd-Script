using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 현재 나와있는 키코드에 맞춰 이미지를 변경, 이미지는 addressable로 로드해서 저장
/// </summary>
public class KeyButtonManager : MonoBehaviour
{
    [SerializeField] private List<KeyButtonListener> handler;

    private Dictionary<string, KeyButtonListener> handlerDict = new();

    public bool IsInit { get; private set; } = false;

    public IEnumerator InitHandler()
    {
        handlerDict.Clear();
        foreach (var h in handler)
        {
            handlerDict.Add(h.KeyID, h);
        }

        yield return null;

        IsInit = true;
    }

    public void ImageChange(string keyID)
    {
        KeyCode code = KeyboardManager.Instance.TempKeyMap[keyID];

        if (KeyMatching.CodeToString(code) is not KeyString key)
        {
            DebugLogger.Error($"[KeyButtonManager] {code}를 keyString으로 변환 실패!");
            return;
        }

        if(!handlerDict.TryGetValue(keyID, out var listener))
        {
            DebugLogger.Error($"[KeyButtonManager] 이미지 체인지 스크립트 {keyID}가 존재하지 않음!");
            return;
        }

        var data = KeyDataDict.keyDict[key];
        listener.Image.sprite = data.keySprite;
        float x = data.spriteSize;
        float y = 100f;

        if (key == KeyString.MOUSE0 ||
            key == KeyString.MOUSE1 ||
            key == KeyString.MOUSE2)
        {
            y = 150f;
        }

        Vector2 size = new(x, y);

        listener.Image.rectTransform.sizeDelta = size;
    }

    public void LoadButton(IReadOnlyDictionary<string, KeyCode> dict)
    {
        foreach (var kvp in dict)
        {
            foreach (var h in handler)
            {
                if (h.KeyID == kvp.Key)
                {
                    ImageChange(h.KeyID);
                }
            }
        }
    }

    public void AddAction(Action<string> action)
    {
        foreach (var h in handler)
        {
            h.OnSelectButton += action;
        }
    }

    public void RemoveAction(Action<string> action)
    {
        foreach (var h in handler)
        {
            h.OnSelectButton -= action;
        }
    }
}
