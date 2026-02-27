using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 퀘스트 매니저에 필요한 클래스나 enum이 포함된 파일입니다.
/// </summary>

[System.Serializable]
public class QuestData
{
    public int id;
    public LocalizedText title;
    public LocalizedText description;
    public string reward;
}

// 그래프 json 팁
// {"nodes": [{"id" : 1001}, "nextid" [1002]]
//           {"id" : 1002}   },
// 이런 식으로 같은 챕터 노드는 묶어서 넣어주시면 됩니다.

/// <summary>
/// 인접 리스트용 퀘스트 노드
/// </summary>
[System.Serializable]
public class QuestNode
{
    public int id;                                          // 퀘스트 노드 id
    public List<int> nextIds = new();                       // 다음으로 이어질 퀘스트 ID들
    public List<QuestCondition> preConditions = new();      // 선행 조건
    public QuestState state;                                // 노드 종류 (메인, 서브, 반복)
}

/// <summary>
/// 퀘스트 선행조건에 필요한 요소들입니다.
/// </summary>
[System.Serializable]
public class QuestCondition
{
    public ConditionType type;        // 조건 종류
    public string target;                // 조건 대상
    public int value;                 // 필요한 수치
}
// 사용방법 예시
// 마을 진입 완료 + 마을 평판 50 이상이어야지만 퀘스트 발생시
// type : "QuestComplete", target : "Q001", value : 1
// type : "REPUTATITONCHECK", target : "Village", value : 50

[System.Serializable]
public class QuestProgressData
{
    public int id;
    public bool isActive;
    public bool isCompleted;
    public int currentStep;
}

/// <summary>
/// 퀘스트 노드를 묶어주는 용도입니다. 불러와서 wrapper.nodes 를 foreach로 분리해서 add 하세요
/// </summary>
[System.Serializable]
public class QuestWrapper
{
    public List<QuestNode> nodes = new();
}


/// <summary>
/// 퀘스트 세이브 데이터를 묶어주는 용도입니다.
/// </summary>
[System.Serializable]
public class QuestSaveWrapper
{
    public List<QuestProgressData> list;
    public QuestSaveWrapper(List<QuestProgressData> list) => this.list = list;
}

/// <summary>
/// 퀘스트 선행 조건 종류 enum
/// </summary>
public enum ConditionType
{
    QUESTCOMPLETE,              // 특정 퀘스트 완료 여부
    REPUTATIONCHECK,            // 평판 수치
    ITEMOWNED,                  // 아이템 보유
    FLAGTRUE,                   // 이벤트 플래그
    LEVELCHECK,                 // 플레이어 레벨 조건
    MONSTERKILLED               // 몬스터 처치 조건
}

public enum QuestState
{
    MAIN,       // 메인 퀘스트
    SUB,        // 서브 퀘스트
    GRINDING    // 반복 퀘스트
}





