using System.Collections.Generic;
using UnityEngine;
using System;
using Newtonsoft.Json;
using UnityEngine.AddressableAssets;
using System.Threading.Tasks;
using System.Collections;

public class UILocalizeManager : SingletonBase<UILocalizeManager>
{
    private Dictionary<LanguageCode, Dictionary<string, string>> allLanguageDict = new();

    public bool IsReady { get; private set; }


    protected override void Awake()
    {
        base.Awake();

        if (IsReady) return;

        StartCoroutine(PreLoad());
    }

    private IEnumerator PreLoad()
    {
        foreach (LanguageCode code in System.Enum.GetValues(typeof(LanguageCode)))
        {
            string path = $"UI_{code.ToString()}";
            Debug.Log($"Load Label: {path}");
            var texts = Addressables.LoadAssetsAsync<TextAsset>(path);
            yield return texts;

            var resultDict = new Dictionary<string, string>();

            foreach (var json in texts.Result)
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(json.text);
                foreach (var kvp in dict)
                {
                    resultDict[kvp.Key] = kvp.Value;
                }
            }

            allLanguageDict[code] = resultDict;

            Addressables.Release(texts);
        }

        yield return null;

        IsReady = true;
    }

    public string Get(LanguageCode code, string name)
    {
        if (allLanguageDict.TryGetValue(code, out var langDict))
        {
            if (langDict.TryGetValue(name, out var value))
                return value;
        }

        DebugLogger.Error($"[UILocalizeManager] {code} 언어 딕셔너리에서 {name} 키 존재하지 않음!!");
        return "";
    }
}
