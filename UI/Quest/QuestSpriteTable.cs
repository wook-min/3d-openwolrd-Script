using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class QuestSpriteTable : MonoBehaviour
{
    // 테이블이고, 실제로 스프라이트가 아닌, 라벨이나 이름을 저장해두는 json입니다!
    private Dictionary<int, string> questSpriteTable = new();

    public bool IsInit { get; private set; } = false;

    private IEnumerator Start()
    {
        yield return LoadJson();
    }

    private IEnumerator LoadJson()
    {
        var data = Addressables.LoadAssetAsync<TextAsset>("Quest Sprite Name Table");
        yield return data;

        var result = JsonConvert.DeserializeObject<List<QuestSpriteNameTable>>(data.Result.text);
        questSpriteTable.Clear();
        foreach (var kvp in result)
        {
            questSpriteTable[kvp.id] = kvp.name;
        }

        IsInit = true;
        data.Release();
        yield return null;
    }

    public async Task<Sprite> LoadSpriteAsync(int id)
    {
        if (!questSpriteTable.TryGetValue(id, out var name))
        {
            DebugLogger.Error($"[QuestSpriteTable] 현재 요청한 퀘스트id : {id}에 대한 " +
                $"스프라이트값이 없습니다!");
            return default;
        }

        var data = Addressables.LoadAssetAsync<Sprite>(name);
        await data.Task;

        return data.Result;  
    }


}

[Serializable]
public class QuestSpriteNameTable
{
    public int id;
    public string name;
}
