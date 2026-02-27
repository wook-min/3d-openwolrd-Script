using UnityEngine;

public static class DebugLogger
{
#if UNITY_EDITOR
    public static void Log(string msg) => Debug.Log(msg);
    public static void Warn(string msg) => Debug.LogWarning(msg);

#else
    public static void Log(string msg) {}
    public static void Warn(string msg) {}
#endif

    public static void Error(string msg) => Debug.LogError(msg);
}
