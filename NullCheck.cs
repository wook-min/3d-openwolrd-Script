using Unity.VisualScripting;
using UnityEngine;

public static class NullCheck 
{
    public static bool TryGet<T>(GameObject go, out T result) where T : Component
    {
        result = go.GetComponent<T>();

        if (result == null)
        {
            Debug.LogError($"{go.name}에 {typeof(T).Name} 컴포넌트가 없습니다!");
            return false;
        }

        return true;
    }

    public static bool TryGetInChild<T>(GameObject go, out T result) where T : Component
    {
        result = go.GetComponentInChildren<T>(true);

        if (result == null)
        {
            Debug.LogError($"{go.name}에 {typeof(T).Name} 컴포넌트가 없습니다!");
            return false;
        }

        return true;
    }

    public static bool TryGetInParent<T>(GameObject go, out T result) where T : Component
    {
        result = go.GetComponentInParent<T>(true);

        if (result == null)
        {
            Debug.LogError($"{go.name}에 {typeof(T).Name} 컴포넌트가 없습니다!");
            return false;
        }

        return true;
    }

}
