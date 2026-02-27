using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

public class QuestList : MonoBehaviour
{
    [Header("스크롤 뷰 content")]
    [SerializeField] private Transform content;
    [SerializeField] private LayoutGroup layoutGroup;
    [SerializeField] private ContentSizeFitter fitter;

    [Header("퀘스트 이벤트 SO")]
    [SerializeField] private GameEvent_Int onQuestStarted;
    [SerializeField] private GameEvent_Int onQuestFinished;

    // 관리용 딕셔너리
    private Dictionary<int, QuestElement> questDict = new();
    public IReadOnlyDictionary<int, QuestElement> QuestDict => questDict;
    // 간이 풀링용 큐
    private Queue<QuestElement> questQueue = new();
    // 정렬용 id 리스트
    private List<int> sortList = new();
    private List<int> tempList = new();

    public bool IsInit { get; private set; } = false;

    public event Action<int> OnQuestInputed; // 퀘스트 넣을 때 이벤트 발생
    
    private GameObject prefab;

    // 리스트 정렬하기 Transform.SetSiblingIndex : 자동으로 뒤로 밀어줌
    // (리스트 add 시 밀리는 것과 동일)
    // 버튼 온오프 : 이전 버튼을 기억해뒀다가, 오프하고 다음것을 온


    #region 생명주기
    private IEnumerator Start()
    {
        yield return LoadPrefab();
        yield return LoadList();
    }
    private void OnEnable()
    {
        if (!IsInit)
        {
            RegistEvent();

            IsInit = true;
        }

        if (tempList.Count != sortList.Count)
        {
            StartCoroutine(SortList());
        }
    }

    private void OnDestroy()
    {
        UnregistEvent();
    }
    #endregion



    private void RegistEvent()
    {
        onQuestStarted.Register(AddList);
        onQuestFinished.Register(RemoveList);
    }

    private void UnregistEvent()
    {
        onQuestStarted.Unregister(AddList);
        onQuestFinished.Unregister(RemoveList);
    }

    #region 리스트관련 함수
    private IEnumerator LoadList()
    {
        yield return new WaitUntil(() => QuestManager.Instance.IsInit);
        var table = QuestManager.Instance.CurrentQuest;

        foreach (var data in table)
        {
            AddList(data);
            sortList.Add(data);
        }

        sortList.Sort();
    }

    private void AddList(int questId)
    {
        if (!questDict.ContainsKey(questId))
        {
            var element = GetElement();
            questDict[questId] = element;

            element.SetText(QuestManager.Instance.QuestTable[questId].title.GetText(
                    SettingsManager.Instance.CurrentSettings.language));
            element.SetFilledImage(false);

            sortList.Add(questId);
            OnQuestInputed?.Invoke(questId);
        }
        else
        {
            DebugLogger.Error($"[Quest List] 이미 있는 id {questId}를 추가하려 했습니다!");
            return;
        }
    }

    private void RemoveList(int questId)
    {
        if (questDict.ContainsKey(questId))
        {
            sortList.Remove(questId);
            var element = questDict[questId];
           
            questDict.Remove(questId);

            ReturnToPool(element);
        }
    }

    private IEnumerator SortList()
    {
        fitter.enabled = false;
        layoutGroup.enabled = false;
        sortList.Sort();
        for (int i = 0; i < sortList.Count; i++)
        {
            questDict[sortList[i]].gameObject.transform.SetSiblingIndex(i);
        }
        yield return null;
        fitter.enabled = true;
        layoutGroup.enabled = true;

        tempList = sortList;
    }

    #endregion

    #region 간이 캐싱

    private QuestElement GetElement()
    {
        QuestElement go;

        if (questQueue.Count <= 0)
        {
            var clone = Instantiate(prefab, content);
            if (clone.TryGetComponent<QuestElement>(out var element))
            {
                go = element;
            }
            else
            {
                DebugLogger.Error($"[Quest List] {clone.name}에 QuestElement 스크립트가 없습니다!");
                return null;
            }
        }
        else
        {
            var element = questQueue.Dequeue();
            go = element;
        }

        go.gameObject.SetActive(true);
        return go;
    }

    private void ReturnToPool(QuestElement element)
    {
        element.gameObject.SetActive(false);

        questQueue.Enqueue(element);
    }

    private IEnumerator LoadPrefab()
    {
        var data = Addressables.LoadAssetAsync<GameObject>("Quest Element");
        yield return data;

        prefab = data.Result;
        data.Release();
        yield return null;
    }

    #endregion


}
