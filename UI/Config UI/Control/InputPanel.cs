using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputPanel : MonoBehaviour
{
    [Header("액션 키")]
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI currentKeyName; // 현재 선택한 액션 키(string)
    [SerializeField] private Image currentKeyImage; // 현재 입력한 키 이미지

    [Header("이벤트 추적용(버튼)")]
    [SerializeField] private CheckBox checkBox;

    private Dictionary<string, string> LangDict = new();
    private string currentKeyID;

    private bool isInit = false;
    private bool isListen = false;

    public KeyCode currentKey { get; private set; }

    #region 생체주기
    private void OnEnable()
    {
        if (!isInit)
        {
            button.onClick.AddListener(OnClick);
            checkBox.applyAction += Apply;
            checkBox.cancelAction += Cancel;

            #region 언어교환 딕셔너리 초기화
            LangDict.Clear();
            LangDict.Add("Up", "위");
            LangDict.Add("Down", "아래");
            LangDict.Add("Left", "왼쪽");
            LangDict.Add("Right", "오른쪽");
            LangDict.Add("Dodge", "구르기");
            LangDict.Add("ViewFixed", "시점 고정");
            LangDict.Add("InteractionKey", "상호작용");
            LangDict.Add("WeaponGimmickUse", "메인 장비 사용");
            LangDict.Add("WeaponGimmickChange", "메인 장비 교체");
            LangDict.Add("GimmickUse", "서브 장비 사용");
            LangDict.Add("GimmickChange", "서브 장비 교체");
            LangDict.Add("Heal", "회복");
            LangDict.Add("TabKey", "탭키");
            LangDict.Add("Inventory", "인벤토리");
            LangDict.Add("QuestUI", "퀘스트창");
            LangDict.Add("MiniMap", "미니맵");
            LangDict.Add("CharacterUI", "캐릭터창");
            LangDict.Add("GimmickUI", "특수장비창");
            LangDict.Add("SettingUI", "설정창");
            #endregion

            isInit = true;
        }
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnClick);
        checkBox.applyAction -= Apply;
        checkBox.cancelAction -= Cancel;
    }

    #endregion


    private void OnClick()
    {
        if (isListen) return;

        StartCoroutine(WaitInput());
    }


    #region 키 입력 코루틴
    private IEnumerator WaitInput()
    {
        yield return null;

        isListen = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yield return new WaitUntil(() => InputKey());

        if (KeyMatching.CodeToString(currentKey) is not KeyString key)
        {
            DebugLogger.Error($"[InputPanel] {currentKey}을 KeyString 으로 변환 실패!");
            yield break;
        }

        currentKeyImage.sprite = KeyDataDict.GetKey(key);

        yield return null;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isListen = false;
    }

    private bool InputKey()
    {
        if (isListen && Input.anyKeyDown)
        {
            KeyCode? code = DetectPressedKey();
            if (code != null)
            {
                currentKey = (KeyCode)code;
                return true;
            }
        }

        return false;
    }

    private KeyCode? DetectPressedKey()
    {
        foreach (KeyCode c in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(c))
            {
                return c;
            }
        }
        return null;
    }

    #endregion

    public void OpenInit(string text, KeyCode code, Sprite sprite)
    {
        gameObject.SetActive(true);
        if (LanguageManager.CurrentLanguage == LanguageCode.KR)
        {
            if (LangDict.TryGetValue(text, out var koText))
            {
                currentKeyID = text;
                currentKeyName.text = koText;
            }
            else
            {
                DebugLogger.Error("[InputPanel] 한글로 변환 실패!");
                currentKeyID = text;
                currentKeyName.text = text;
            }
        }
        else if (LanguageManager.CurrentLanguage == LanguageCode.EN)
        {
            currentKeyID = text;
            currentKeyName.text = text;
        }
            
        currentKey = code;
        currentKeyImage.sprite = sprite;
    }

    public void Apply()
    {
        KeyboardManager.Instance.SetTempKey(currentKeyID, currentKey);
        gameObject.SetActive(false);
    }

    public void Cancel()
    {
        gameObject.SetActive(false);
    }



}
