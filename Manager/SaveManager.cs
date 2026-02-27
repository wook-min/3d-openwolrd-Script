using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class SaveManager : SingletonBase<SaveManager>
{
    private bool autoSave = true;
    private float autoSaveInterval = 300f;
    private float timer = 0f;

    // 일단 적용할지 말지 고민좀
    private const int BackupCount = 3; // 최근 3개 파일 백업
    private static readonly byte[] hmacKey = Encoding.UTF8.GetBytes("임시");

    private void Update()
    {
        if (!autoSave) return;

        timer += Time.deltaTime;

        if (timer >= autoSaveInterval)
        {
            SaveToSlot(0);
            timer = 0f;
        }
    }

    public void SaveToSlot(int slot)
    {
        string path = GetSavePath(slot);
        PlayerData data = GameManager.Instance.playerData;

        data.storyFlagsSerialized = new List<string>(data.storyFlags);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    public void LoadFromSlot(int slot)
    {
        string path = GetSavePath(slot);
        if (!File.Exists(path))
        {
            DebugLogger.Warn($"[SaveManager] 슬롯 {slot}에 저장된 파일이 없습니다.");
            return;
        }

        string json = File.ReadAllText(path);
        PlayerData loadData = JsonUtility.FromJson<PlayerData>(json);
        loadData.storyFlags = new HashSet<string>(loadData.storyFlagsSerialized ?? new List<string>());

        GameManager.Instance.playerData = loadData;
        DebugLogger.Log($"[SaveManager]슬롯 {slot}에서 데이터 불러오기 완료");
    }

    public void DeleteSlot(int slot)
    {
        string path = GetSavePath(slot);
        if (File.Exists(path))
        {
            File.Delete(path);
            DebugLogger.Log($"[SaveManager] 슬롯 {slot} 저장 파일 삭제됨");
        }
    }

    private string GetSavePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"Player_save_slot{slot}.json");
    }
}
