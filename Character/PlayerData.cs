using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public Vector3 savedPosition;
    public float currentHP;

    public List<ItemData> inventory;
    public List<EquipmentData> equipmentItems; // 무기 + 장비 + 기믹 아이템

    // WorldTimeManager에서 받아올 것
    public int loopCount; 
    public int currentDay;
    public TimeSegment currentSegment;

    // 받아와서 특정 기믹에 따라 상호작용 가능하게 만들기
    // ex
    // if(GameManager.Instance.playerData.unlockedGimmicks.Contains("WindGimmick"))

    // 기믹은 총 5가지
    // ElectricBoots, Bow, Bomb, FireGimmick, WindGimmick
    public List<string> unlockedGimmicks;

    // 저장할 키 코드 입니다.
    public List<KeyCode> savedKeyBindings;

    // 퀘스트 진행 상태 저장용 리스트입니다.
    public QuestSaveWrapper questSaveData;

    // 스토리 라인과 컷신 여부 입니다.
    [System.NonSerialized] public HashSet<string> storyFlags = new();
    // 해쉬셋 변환용 리스트 입니다.
    public List<string> storyFlagsSerialized;

    // 월드 내 파괴 가능한 벽 오브젝트의 저장상태 입니다.
    public List<string> interactedObjectIds;
}
