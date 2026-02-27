using UnityEngine;

[System.Serializable]
public class LocalizedText
{
    public string Korean;
    public string English;

    public string GetText(LanguageCode langCode)
    {
        return langCode switch
        {
            LanguageCode.KR => Korean,
            LanguageCode.EN => English,
            _ => Korean // 기본값
        };
    }
}

public static class LanguageManager // KR, EN 보유
{
    public static LanguageCode CurrentLanguage { get; private set; } = LanguageCode.KR;

    public static void ApplyLanguage(LanguageCode langCode)
    {
        CurrentLanguage = langCode;
    }
}

public enum LanguageCode
{
    KR,
    EN,
}
