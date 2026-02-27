using UnityEngine;
/// <summary>
/// Lazy Singleton + Resource Load 베이스입니다. 싱글톤이 씬에 없으면
/// 자동으로 프리팹에서 로드시킵니다.
/// </summary>
/// <typeparam name="T"></typeparam>
public class SingletonBase<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    public static T Instance
    {
        get
        {
            if (!Application.isPlaying)
            {
                DebugLogger.Warn($"{typeof(T).Name} Instance called while not playing — skipped.");
                return null;
            }

            if (_instance != null) return _instance;

            // 씬에 있는지 체크
            _instance = FindFirstObjectByType<T>();
            if (_instance != null) return _instance;

            // Resources에서 프리팹 로드
            string path = $"Managers/{typeof(T).Name}";
            var prefab = Resources.Load<T>(path);

            if (prefab != null)
            {
                _instance = Instantiate(prefab);
                _instance.name = typeof(T).Name;
                DebugLogger.Log($"{typeof(T).Name} 프리팹에서 로드 완료");
            }
            else
            {
                _instance = new GameObject(typeof(T).Name + "_AutoSpawned").AddComponent<T>();
                DebugLogger.Warn($"{typeof(T).Name} 프리팹이 없어서 빈 객체로 임시 생성");
            }

            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this as T;
    }
}
