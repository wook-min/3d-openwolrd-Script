using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class PoolManager : SingletonBase<PoolManager>
{
    [SerializeField] List<PoolObjectData> poolData;

    Dictionary<PoolCategory, Dictionary<string, Queue<GameObject>>> poolMap = new();

    protected override void Awake()
    {
        base.Awake();

        LoadAllSO();
    }

    private void LoadAllSO()
    {
        var allSO = Resources.LoadAll<PoolObjectData>("SO");
        foreach (var data in allSO)
        {
            if (!poolData.Contains(data))
                poolData.Add(data);

            // 카테고리별 딕셔너리 초기화
            if (!poolMap.ContainsKey(data.category))
                poolMap[data.category] = new Dictionary<string, Queue<GameObject>>();

            // 객체명으로 풀 초기화
            if (!poolMap[data.category].ContainsKey(data.objectName))
                InitiallizePool(data);
        }
    }

    // 풀카테고리와 또 다른 딕셔너리(string, Queue)를 키와 밸류로 가지는 딕셔너리 poolMap을 초기화하는 함수
    public void InitiallizePool(PoolObjectData data)
    {
        if (!poolMap.ContainsKey(data.category))
            poolMap[data.category] = new Dictionary<string, Queue<GameObject>>();

        if (!poolMap[data.category].ContainsKey(data.objectName))
        {

            var queue = new Queue<GameObject>();
            for (int i = 0; i < data.initializeSize; i++)
            {
                var obj = Instantiate(data.prefab, transform);
                obj.name = data.objectName + "_pooled";
                obj.SetActive(false);
                queue.Enqueue(obj);
            }

            poolMap[data.category][data.objectName] = queue;
        }
    }

    // SO를 안다면 사용하는 Get 함수
    public GameObject Get(PoolObjectData data, Transform parent = null)
    {
        InitiallizePool(data);

        var dict = poolMap[data.category];
        GameObject obj;

        if (dict[data.objectName].Count > 0)
        {
            Debug.Log($"[PoolManager] Get called for: {data.name}");
            Debug.Log($"[PoolManager] Prefab = {data.prefab}");
            Debug.Log($"[PoolManager] Category = {data.category}, ObjectName = {data.objectName}");
            obj = dict[data.objectName].Dequeue();
        }
        else
        {
            Debug.Log($"[PoolManager] Get called for: {data.name}");
            Debug.Log($"[PoolManager] Prefab = {data.prefab}");
            Debug.Log($"[PoolManager] Category = {data.category}, ObjectName = {data.objectName}");
            obj = Instantiate(data.prefab, parent ?? transform);
        }

        if (parent != null)
            obj.transform.SetParent(parent);

        obj.SetActive(true);

        var poolable = obj.GetComponent<IPoolable>();
        poolable?.OnGetFromPool();

        return obj;
    }

    // SO를 모르고, 오브젝트 이름만 알고 있을 때 사용하는 오버라이드 Get 함수
    public GameObject Get(string objectName, PoolCategory category = PoolCategory.Monster,
        Transform parent = null)
    {
        var data = poolData.Find(d => d.category == category
        && d.objectName == objectName);
        if (data == null)
        {
            DebugLogger.Warn($"Pool data not found for {category} / {objectName}");
            return null;
        }

        return Get(data, parent);
    }

    public void ReturnToPool(GameObject obj)
    {
        var poolable = obj.GetComponent<IPoolable>();
        if (poolable == null)
        {
            DebugLogger.Warn("ReturnToPool : IPoolable not found");
            Destroy(obj);
            return;
        }

        poolable.OnReturnToPool();

        PoolObjectData data = poolable.poolData;
        InitiallizePool(data);

        obj.SetActive(false);
        poolMap[data.category][data.objectName].Enqueue(obj);
    }
}
