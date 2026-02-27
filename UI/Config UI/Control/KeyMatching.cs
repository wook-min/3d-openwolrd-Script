using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using static UnityEngine.Rendering.DebugUI;

/// <summary>
/// 키보드매니저에 저장된 값과 버튼 사이를 연결해줍니다. 또한 키스트링과 키코드를 변환해줍니다.
/// </summary>
public static class KeyMatching
{
    private static Dictionary<KeyString, KeyCode> keyMatchingDict = new();
    private static Dictionary<KeyCode, KeyString> codeMatchingDict = new();

    public static bool IsInit { get; private set; } = false;

    public static IEnumerator Load()
    {
        var keyJson = Addressables.LoadAssetAsync<TextAsset>("KEYMAPPING");
        yield return keyJson;

        var result = keyJson.Result;
        var list = JsonConvert.DeserializeObject<List<KeyMatch>>(result.text);
        keyMatchingDict.Clear();
        codeMatchingDict.Clear();

        foreach (var kvp in list)
        {
            var ks = Enum.Parse<KeyString>(kvp.keyString);
            var kc = Enum.Parse<KeyCode>(kvp.keyCode);

            keyMatchingDict[ks] = kc;
            codeMatchingDict[kc] = ks;
        }

        yield return null;
        
        IsInit = true;
    }

    // keyString 값을 keyCode로 변환
    public static KeyCode? StringToCode(KeyString key)
    {
        if (keyMatchingDict.TryGetValue(key, out var code))
        {
            return code;
        }

        return null;
    }

    // KeyCode를 keyString으로 변환
    public static KeyString? CodeToString(KeyCode code)
    {
        if (codeMatchingDict.TryGetValue(code, out var key))
            return key;

        return null;
    }
}

[Serializable]
public class KeyMatch
{
    public string keyString;
    public string keyCode;
}
