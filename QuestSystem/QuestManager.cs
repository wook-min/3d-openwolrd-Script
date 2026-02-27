using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class QuestManager : SingletonBase<QuestManager>
{
    /// <summary>
    /// 인접 리스트용 questGraph와, 퀘스트 데이터를 id, QuestData로 저장하는 questTable
    /// 분기형 조건 탐색은 graph로, 불러오는 것은 table로 처리해서 효율적
    /// QuestData : title, descripttion, reward(string), bool isCompleted, int id 존재
    /// </summary>
    private Dictionary<int, QuestData> questTable = new();
    private Dictionary<int, QuestNode> questGraph = new();

    public IDictionary<int, QuestData> QuestTable => questTable;

    private Dictionary<int, QuestProgressData> questSaveData = new(); // 세이브 전용
    private HashSet<int> currentQuest = new();                        // 활성 퀘스트 추적
    public HashSet<int> CurrentQuest => currentQuest;

    [Header("이벤트 SO")]
    [SerializeField] private GameEvent_String onMonsterDied; // 몬스터 처치 시 이벤트
    [SerializeField] private GameEvent_String onItemAcquired; // 아이템 획득 시 이벤트
    [SerializeField] private GameEvent_Int onPlayerLevelUp; // 플레이어 레벨 업 시 이벤트
    [SerializeField] private GameEvent_String onFlagTriggered; // 플래그 트리거 이벤트
    [SerializeField] private GameEvent_Int onReputationChanged; // 평판 변경 이벤트
    [SerializeField] private GameEvent_Int onQuestFinished; // 퀘스트 완성 시 이벤트
    [SerializeField] private GameEvent_Int onQuestStarted; // 퀘스트 시작 시 이벤트
    public bool IsInit { get; private set; } = false;

    // json에서 파일 불러와서 딕셔너리에 add
    protected override void Awake()
    {
        base.Awake();
    }

    private IEnumerator Start()
    {
        yield return LoadQuestTable();
        yield return LoadQuestGraph();
    }

    private void OnEnable()
    {
        if (!IsInit)
        {
            RegistEvent();

            IsInit = true;
        }
    }

    private void OnDestroy()
    {
        UnregistEvent();
    }


    private IEnumerator LoadQuestTable()
    {
        var QuestDataAdd = Addressables.LoadAssetsAsync<TextAsset>("QuestData");
        yield return QuestDataAdd;

        foreach (var data in QuestDataAdd.Result)
        {
            var questData = JsonUtility.FromJson<QuestData>(data.text);
            questTable.Add(questData.id, questData);
        }

        Addressables.Release(QuestDataAdd);
        yield return null;
    }

    private IEnumerator LoadQuestGraph()
    {
        var QuestNodeJson = Addressables.LoadAssetsAsync<TextAsset>("QuestNode");
        yield return QuestNodeJson;

        foreach (var data in QuestNodeJson.Result)
        {
            var wrapper = JsonUtility.FromJson<QuestWrapper>(data.text);

            foreach (var node in wrapper.nodes)
            {
                questGraph.Add(node.id, node);
            }
        }

        Addressables.Release(QuestNodeJson);
        yield return null;
    }

    #region 이벤트 SO 관련 등록용
    private void RegistEvent()
    {
        onMonsterDied.Register(OnMonsterKilled);
        onItemAcquired.Register(OnItemAcquired);
    }

    private void UnregistEvent()
    {
        onMonsterDied.Unregister(OnMonsterKilled);
        onItemAcquired.Unregister(OnItemAcquired);
    }

    private void OnMonsterKilled(string monsterId)
    {
        // 몬스터 처리 횟수 관련 퀘스트 체크 + 특정 몬스터 처치 시 선행 조건 완료
        CheckCondition(ConditionType.QUESTCOMPLETE, monsterId);
    }

    private void OnItemAcquired(string itemId)
    {
        // 특정 아이템 습득 or 아이템 횟수 
        CheckCondition(ConditionType.ITEMOWNED, itemId);
    }

    #endregion

    public void LoadQuestSaveData(QuestSaveWrapper saveData)
    {
        if (saveData == null || saveData.list == null)
        {
            DebugLogger.Warn("[QuestManager] 불러올 퀘스트 세이브 데이터가 없습니다");
        }


        questSaveData.Clear();
        foreach (var quest in saveData.list)
        {
            questSaveData.Add(quest.id, quest);
        }

        currentQuest = questSaveData.Values
            .Where(q => q.isActive && !q.isCompleted)
            .Select(q => q.id)
            .ToHashSet();

        DebugLogger.Log("[QuestManager] 퀘스트 세이브 데이터 로드 완료");
    }

    public void SaveQuestData()
    {
        var wrapper = new QuestSaveWrapper(questSaveData.Values.ToList());
        string json = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(Application.persistentDataPath + "/QuestSave.json", json);
    }

    public QuestSaveWrapper GetQuestSaveData()
    {
        return new QuestSaveWrapper(questSaveData.Values.ToList());
    }

    // TODO: ui와 연동해서 퀘스트 시작 조건 충족 시 표시
    // TODO: 현재 추적중인 퀘스트 미니맵에 위치 방향 표시

    


    // 퀘스트를 현재 퀘스트 딕셔너리에 추가합니다.
    public void AddQuest(int id)
    {
        if (questTable.ContainsKey(id))
        {
            currentQuest.Add(id);
        }
        else
        {
            DebugLogger.Error($"[QuestManager] 퀘스트 id가 현재 존재하지 않습니다.");
            return;
        }
    }

    // 퀘스트를 현재 퀘스트 딕셔너리에서 제거합니다.
    public void RemoveQuest(int id)
    {
        if (currentQuest.Contains(id))
        {

            // 퀘스트 완료 체크 + 다음 퀘스트 체크 + 다음 퀘스트들 중 선행 조건 완료됐는지 체크
            // 그렇다면 현재 퀘스트 목록에 넣기.
            currentQuest.Remove(id);
        }
    }


    /// <summary>
    /// 퀘스트 선행 조건 체크하고, 만족했으면 다음 퀘스트 활성화하는 함수
    /// </summary>
    public void CheckCondition(ConditionType type, string target)
    {
        foreach (var questID in currentQuest.ToList())
        {
            var node = questGraph[questID];
            var conditions = node.preConditions;

            bool related = node.preConditions.Any(c => c.type == type);
            if (!related) continue;

            if (AreAllConditionsMet(questID, target))
            {
                UnlockNextQuest(questID, target);
            }
        }
    }

    private bool IsConditionMet(QuestCondition c, string target = "")
    {
        switch (c.type)
        {
            case ConditionType.QUESTCOMPLETE:
                return questSaveData[int.Parse(c.target)].isCompleted;
            case ConditionType.REPUTATIONCHECK:
                return false;  // ReputationManager 필요
            case ConditionType.ITEMOWNED:
                return InventoryManager.Instance.GetTotalItemCountById(target) >= c.value;
            case ConditionType.FLAGTRUE:
                return c.target == target;
            case ConditionType.LEVELCHECK:
                return false; // Player 필요
            case ConditionType.MONSTERKILLED:
                return false; // TODO: 몬스터 킬 카운트 함수 생성 후 추가하기
        }

        return false;
    }

    /// <summary>
    /// 퀘스트 ID를 완료 처리하고, 다음 퀘스트를 불러옵니다.
    /// </summary>
    /// <param name="questId"></param>
    private void UnlockNextQuest(int questId, string target)
    {
        // 혹시나 퀘스트 진행도 저장 딕셔너리에 없을 경우 추가
        if (!questSaveData.ContainsKey(questId))
        {
            questSaveData[questId] = new QuestProgressData()
            {
                id = questId,
                isActive = true,
                isCompleted = false,
                currentStep = 0
            };
        }

        // 현재 퀘스트 완료 처리
        questSaveData[questId].isCompleted = true;
        onQuestFinished?.Raise(questId);
        questSaveData[questId].isActive = false;

        currentQuest.Remove(questId);

        // 다음 퀘스트 목록 가져오기
        var nextList = questGraph[questId].nextIds;

        foreach (var nextId in nextList)
        {
            // 진행도 저장 딕셔너리에 없으면 생성
            if (!questSaveData.ContainsKey(nextId))
            {
                questSaveData[nextId] = new QuestProgressData()
                {
                    id = nextId,
                    isActive = false,
                    isCompleted = false,
                    currentStep = 0
                };
            }

            // 선행 조건 충족 검사
            if (AreAllConditionsMet(nextId, target))
            {
                questSaveData[nextId].isActive = true;
                currentQuest.Add(nextId);
                onQuestStarted?.Raise(nextId);

                DebugLogger.Log($"[Quest Manager] {nextId} 퀘스트 활성화됨");
            }
        }
    }

    private bool AreAllConditionsMet(int questId, string target)
    {
        var node = questGraph[questId];

        foreach (var c in node.preConditions)
        {
            if (!IsConditionMet(c, target))
                return false;
        }

        return true;
    }

}



