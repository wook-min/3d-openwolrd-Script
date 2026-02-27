using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 키보드 설정용 매니저입니다. 스트링으로 구성되어 있으며, 이걸 교체하면 전체적인 키 세팅이 변경되게 됩니다.
public class KeyboardManager : SingletonBase<KeyboardManager>
{
    // 필요한 키(기본 설정값)
    // 상하좌우(wasd), 회피키(shift), 활 활성화(q), 화살 교체(tab + 마우스 상하좌우), 폭탄(e)
    // 화염아뮬렛(임시이름)(z)(흡수 후 방출은 z꾹)
    // 전류장화(임시이름)(x < 방출 시)
    // 바람망토(임시이름)(r < 액티브 짧은 무적기)(space < 바람지대 활공기)
    // 힐링포션(g)

    // 인벤토리(i), 미니맵(m), 퀘스트 창(p), 캐릭터창(j), 스킬창(k)
    // 상호작용키(f)
    // 락온키(마우스 휠 클릭)
    // 추후 추가 할수도 있음
    #region 키보드 기본 세팅
    [Header("상하좌우 키")]
    public static string Up = "Up";
    public static string Down = "Down";
    public static string Left = "Left";
    public static string Right = "Right";
    public static string Sprint = "Sprint";
    public static string Jump = "Jump";
    public static string Dodge = "Dodge";
    public static string InteractionKey = "InteractionKey";
    public static string LockOn = "LockOn";

    [Header("캐릭터 장비 및 움직임 키")]
    public static string WeaponGimmickUse = "WeaponGimmickUse";
    public static string WeaponGimmickChange = "WeaponGimmickChange";
    public static string GimmickUse = "GimmickUse";
    public static string GimmickChange = "GimmickChange";
    public static string Heal = "Heal";
    public static string TabKey = "TabKey";

    [Header("UI 키")]
    public static string Inventory = "Inventory";
    public static string QuestUI = "QuestUI";
    public static string MiniMap = "MiniMap";
    public static string CharacterUI = "CharacterUI";
    public static string GimmickUI = "GimmickUI";
    public static string SettingUI = "SettingUI";

    #endregion

    // 실제 키맵
    private Dictionary<string, KeyCode> keyMap = new();
    public IReadOnlyDictionary<string, KeyCode> KeyMap => keyMap;

    // 변경 시 임시로 사용할 맵
    private Dictionary<string, KeyCode> tempKeyMap = new();
    public IReadOnlyDictionary<string, KeyCode> TempKeyMap => tempKeyMap;

    public event Action<string, KeyCode, bool> OnTempKeyChanged;
    // 설정에서 바뀔 키세팅 UI용 이벤트함수
    // bool >> true(중복), false(정상)

    public bool IsInit { get; private set; } = false;

    protected override void Awake()
    {
        base.Awake();

        StartCoroutine(LoadDefaultBindings());
    }

    private IEnumerator LoadDefaultBindings()
    {
        TextAsset json = Resources.Load<TextAsset>("KeyBinding");
        if (json == null)
        {
            DebugLogger.Error("[KeyboardManager] 키 세팅 json이 없습니다.");
            yield break;
        }

        var wrapper = JsonUtility.FromJson<KeyBindingWrapper>(json.text);
        keyMap.Clear();

        foreach (var binding in wrapper.bindings)
        {
            if (Enum.TryParse(binding.key, out KeyCode code))
            {
                keyMap[binding.id] = code;
            }     
            else
            {
                keyMap[binding.id] = KeyCode.None;
                DebugLogger.Log($"[KeyboardManager] {binding.id} : 키코드가 없습니다.");
            }
        }

        tempKeyMap = new Dictionary<string, KeyCode>(keyMap);

        yield return null;

        IsInit = true;

        Debug.Log("[KeyboardManager] JSON 키 기본 설정 로드 완료");
    }

    #region 키 세팅 함수
    // 키 저장용 함수
    public void SetAnyKey(string keyID, KeyCode keyCode)
    {
        if (keyMap.ContainsKey(keyID))
        {
            keyMap[keyID] = keyCode;
            Debug.Log("[KeyboardManager] 키 수정 완료!");
        }
        else
        {
            DebugLogger.Error($"[KeyboardManager] 딕셔너리에 키 id가 없습니다.");
            return;
        }
    }

    public Dictionary<string, string> GetKeyStringMap()
    {
        var dict = new Dictionary<string, string>();
        foreach (var pair in keyMap)
        {
            dict[pair.Key] = pair.Value.ToString();
        }
        return dict;
    }

    public KeyCode GetKey(string keyID)
    {
        return keyMap[keyID];
    }

    // 키 서로 스왑 함수
    public void SetKeyWithSwap(string targetId, string newId)
    {
        if (targetId == newId)
        {
            DebugLogger.Warn("[KeyboardManager] 바꾸려는 키가 같습니다!");
            return;
        }
        if (!keyMap.ContainsKey(targetId) || !keyMap.ContainsKey(newId))
        {
            DebugLogger.Error("[KeyboardManager] 바꾸려는 키가 없습니다!");
            return;
        }

        KeyCode targetCode = keyMap[targetId];
        KeyCode newCode = keyMap[newId];

        SetAnyKey(targetId, newCode);
        SetAnyKey(newId, targetCode);

        Debug.Log("[KeyboardManager] 키 스왑 완료!");
    }

    // 키 전체 수정 함수
    public void SetAllKey(List<string> id, List<string> key)
    {
        if (id.Count != keyMap.Count || key.Count != keyMap.Count
            || id.Count != key.Count)
        {
            DebugLogger.Error("[KeyboardManager] 키 갯수가 맞지 않습니다!");
            return;
        }

        keyMap.Clear();

        for (int i = 0; i < id.Count; i++)
        {
            if (Enum.TryParse(key[i], out KeyCode parsed))
            {
                keyMap.Add(id[i], parsed);
            }
            else
            {
                keyMap.Add(id[i], KeyCode.None);
                DebugLogger.Error($"[KeyboardManager] {id[i]} 키가 제대로 매핑되지 않았습니다.");
            }
                
        }

        Debug.Log("[KeyboardManager] 전체 키 수정 완료!");
    }

    #endregion

    #region UI용 함수

    public void SetTempKey(string id, KeyCode code)
    {
        bool isDuplicate = tempKeyMap.ContainsValue(code) &&
                           tempKeyMap.First(x => x.Value == code).Key != id;

        tempKeyMap[id] = code;

        OnTempKeyChanged?.Invoke(id, code, isDuplicate);
    }

    public void ApplyTempKeys()
    {
        keyMap = new Dictionary<string, KeyCode>(tempKeyMap);
        DebugLogger.Log("[KeyboardManager] 변경사항 적용 완료");
    }

    public void CancelTempKeys()
    {
        tempKeyMap.Clear();
        tempKeyMap = keyMap;
        DebugLogger.Log("[KeyboardManager] 키 변경 취소됨");
    }

    public bool TryClosePanel()
    {
        bool isClear = true;

        foreach (var key in keyMap)
        {
            if (keyMap[key.Key] != tempKeyMap[key.Key])
            {
                isClear = false;
                break;
            }
        }

        return isClear;
    }
    #endregion
}

[System.Serializable]
public class KeyBinding
{
    public string id;
    public string key;
}

[System.Serializable]
public class KeyBindingWrapper
{
    public List<KeyBinding> bindings = new();
}
