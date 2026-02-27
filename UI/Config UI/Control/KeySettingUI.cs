
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class KeySettingUI : MonoBehaviour
{
    // 키보드 매니저에서 이벤트를 받아 하위 변경 스크립트에게 전달해주는 중앙 허브 스크립트

    [Header("하위 매니저")]
    [SerializeField] private KeyButtonManager buttonManager;
    [SerializeField] private KeyHighlightManager highlightManager;
    [SerializeField] private ButtonClick buttonClick;

    [Header("닫기 버튼")]
    [SerializeField] private Button closeButton; 

    [Header("중복 에러 팝업창")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Button popupClose;

    [Header("변경 저장 안함 팝업창")]
    [SerializeField] private GameObject checkBox;
    [SerializeField] private CheckBox checkBoxSC;

    [Header("인풋 패널")]
    [SerializeField] private InputPanel inputPanel;

    [Header("언어 변경용")]
    [SerializeField] private TextChange textChange;


    public bool IsInit { get; private set; } = false;

    private Dictionary<string, KeyString> actionImageDict = new(); // 매핑된 키들
    private Dictionary<string, KeyString> duplicationDict = new();

    private void Start()
    {
        StartCoroutine(DelayedLanguageInit());
    }

    private void OnEnable()
    {
        if (!IsInit)
        {
            actionImageDict.Clear();
            duplicationDict.Clear();
            KeyboardManager.Instance.OnTempKeyChanged += OnTempChanged;
            closeButton.onClick.AddListener(Close);
            buttonClick.applyAction += Apply;
            buttonClick.cancelAction += Cancel;
            checkBoxSC.applyAction += Apply;
            checkBoxSC.cancelAction += Cancel;
            popupClose.onClick.AddListener(CloseError);
            buttonManager.AddAction(AddAction);
            

            StartCoroutine(InitRoutine());
        }
    }

    private void OnDestroy()
    {
        KeyboardManager.Instance.OnTempKeyChanged -= OnTempChanged;
        SettingsManager.Instance.OnLanguageChanged -= ChangeTextLanguage;
        closeButton.onClick.RemoveListener(Close);
        buttonClick.applyAction -= Apply;
        buttonClick.cancelAction -= Cancel;
        checkBoxSC.applyAction -= Apply;
        checkBoxSC.cancelAction -= Cancel;
        popupClose.onClick.RemoveListener(CloseError);
        buttonManager.RemoveAction(AddAction);
    }

    private IEnumerator InitRoutine()
    {
        yield return StartCoroutine(KeyMatching.Load());
        yield return StartCoroutine(KeyDataDict.Init());
        yield return StartCoroutine(highlightManager.Init());
        yield return new WaitUntil(() => KeyboardManager.Instance.IsInit);
        yield return StartCoroutine(buttonManager.InitHandler());

        LoadKey();
        buttonManager.LoadButton(KeyboardManager.Instance.TempKeyMap);

        SettingsManager.Instance.OnLanguageChanged += ChangeTextLanguage;

        yield return null;
    }

    private IEnumerator DelayedLanguageInit()
    {
        yield return null;
        yield return new WaitUntil(() => UILocalizeManager.Instance.IsReady);
        yield return new WaitUntil(() => textChange.IsReady);
        ChangeTextLanguage(SettingsManager.Instance.CurrentSettings.language);
    }

    public void ChangeTextLanguage(LanguageCode code)
    {
        textChange.ChangeLanguage(code);
    }

    private void LoadKey()
    {
        actionImageDict.Clear();
        duplicationDict.Clear();
        foreach (var keyMap in KeyboardManager.Instance.TempKeyMap)
        {
            if (KeyMatching.CodeToString(keyMap.Value) is not KeyString key)
            {
                DebugLogger.Error($"[KeySettingUI] {keyMap.Value} 변환 실패!");
                continue;
            }

            highlightManager.MappinKey(key);
            actionImageDict.Add(keyMap.Key, key);
        }
    }

    public void OnTempChanged(string id, KeyCode code, bool duplication)
    {
        buttonManager.ImageChange(id);
        ApplyTempKey(id, code, duplication);
    }

    private void ApplyTempKey(string id, KeyCode code, bool duplication)
    {
        if (KeyMatching.CodeToString(code) is not KeyString key)
        {
            DebugLogger.Error($"[KeySettingUI] {code} KeyString 변환 실패!");
            return;
        }

        // 이전에 다른 키로 매핑이 되어있었던 경우
        if (actionImageDict.TryGetValue(id, out var legacyKey))
        {
            highlightManager.UnMappingKey(legacyKey);
            actionImageDict.Remove(id);
        }

        if (duplication)
        {
            // 현재 추가할 키와 이전에 있던 키가 중복된 경우이므로 이전키를 중복딕셔너리에 추가
            if (!duplicationDict.ContainsKey(id))
            {
                var result = actionImageDict.FirstOrDefault(dict => dict.Value == key);
                if (!string.IsNullOrEmpty(result.Key))
                    duplicationDict[result.Key] = key;

            }

            // 중복된 키 딕셔너리에 추가
            duplicationDict[id] = key;
            // 키는 항상 하나이므로 한번만 이미지 변환
            highlightManager.DuplicateKey(key);
        }
        else
        {
            // 변경될 시 중복이 아니라고 판별난 경우이므로, 중복 딕셔너리에서 전부 제외


            var results = duplicationDict.Where(dict => dict.Value == key);

            if (results.Any())
            {
                foreach (var result in results.ToList())
                {
                    duplicationDict.Remove(result.Key);
                }
            }

            actionImageDict.Add(id, key);
            highlightManager.MappinKey(key);
        }
    }

    public void Apply()
    {
        if (CheckDup())
        {
            popupPanel.SetActive(true);
            return;
        }

        KeyboardManager.Instance.ApplyTempKeys();
        // 세팅 저장은 모든 설정창이 종료될 때 실행(분명 이때 렉이 걸릴텐데, 이거 잘 가릴 방법 도모)
    }

    public void Cancel()
    {
        KeyboardManager.Instance.CancelTempKeys();
        LoadKey();
    }

    public void Close()
    {
        if(!KeyboardManager.Instance.TryClosePanel())
        {
            checkBox.SetActive(true);
            return;
        }

        gameObject.SetActive(false);
    }

    public void CloseError()
    {
        if (checkBox.activeSelf)
            checkBox.SetActive(false);

        popupPanel.SetActive(false);
    }


    public bool CheckDup() => duplicationDict.Count > 0;

    // 버튼 클릭시 호출할 이벤트 
    public void AddAction(string keyName)
    {
        KeyCode code = KeyboardManager.Instance.TempKeyMap[keyName];

        if (KeyMatching.CodeToString(code) is not KeyString key)
        {
            DebugLogger.Error($"[KeySettingUI] {code} KeyString 변환 실패!");
            return;
        }

        highlightManager.HighlightKey(key);
        inputPanel.OpenInit(keyName, code, KeyDataDict.GetKey(key));
    }
}
