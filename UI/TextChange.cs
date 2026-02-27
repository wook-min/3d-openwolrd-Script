using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class TextChange : MonoBehaviour
{
    [SerializeField] private List<string> key;
    [SerializeField] private List<TextMeshProUGUI> text;

    private Dictionary<string, TextMeshProUGUI> dict = new();

    public bool IsReady { get; private set; }

    private void Awake()
    {
        IsReady = false;

        if (key.Count() == text.Count())
        {
            for (int i = 0; i < key.Count(); i++)
            {
                dict.Add(key[i], text[i]);
            }

            IsReady = true;
        }
        else
        {
            DebugLogger.Warn($"[TextChange] 키와 텍스트 개수가 다릅니다!");
            return;
        }
    }



    public void ChangeLanguage(LanguageCode code)
    {
        foreach (var pair in dict)
        {
            dict[pair.Key].text = UILocalizeManager.Instance.Get(code, pair.Key);
            if (code == LanguageCode.KR)
            {
                dict[pair.Key].rectTransform.anchoredPosition -= new Vector2(0, 5);
            }
            else if (code == LanguageCode.EN)
            {
                dict[pair.Key].rectTransform.anchoredPosition += new Vector2(0, 5);
            }

        }
    }
}
