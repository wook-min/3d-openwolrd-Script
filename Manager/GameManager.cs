using UnityEngine;

public class GameManager : SingletonBase<GameManager>
{

    public PlayerData playerData;

    // 게임 매니저 안의 플레이어 데이터를 각 매니저로 덮어씌웁니다.
    public void ApplyPlayerData()
    {
        var data = playerData;

        // 퀘스트 진행도 복원
        QuestManager.Instance.LoadQuestSaveData(data.questSaveData);
    }

    // 게임 내 정보를 게임매니저 안의 플레이어 데이터에 저장합니다.
    public void UpdatePlayerDataFromWorld()
    {
        var data = playerData;

        // TODO: PlayerContorller 구현되면 포지션 저장
        // data.savePosition = PlayerController.Instance.transform.position;
        // data.currentHP = PlayerController.Instance.healthComponent.CurrentHP;

        // TODO: InventoryManager 구현 시 인벤토리 저장
        // data.inventory = InventoryManager.Instance.GetCurrentItems();

        // TODO: EquipmentManager 구현되면 장비 저장
        // data.equipmentItems = EquipmentManager.Instance.GetEquippedItems();

        // TODO: GimmickManager 구현되면 기믹 상태 저장
        // data.unlockedGimmicks = GimmickManager.Instance.GetUnlockedList();

        // TODO: 시간 시스템 연결되면 현재 시간 저장
        // data.loopCount = WorldTimeManager.Instance.LoopCount;
        // data.currentDay = WorldTimeManager.Instance.CurrentDay;
        // data.currentSegment = WorldTimeManager.Instance.CurrentSegment;

        // TODO: 키 설정 저장
        // data.savedKeyBindings = new List<KeyCode>(KeyboardManager.Instance.KeySetList);

        // TODO: 스토리 플래그 저장
        // data.storyFlagsSerialized = new List<string>(data.storyFlags);

        // 퀘스트 상태 저장
        data.questSaveData = QuestManager.Instance.GetQuestSaveData();
    }
}
