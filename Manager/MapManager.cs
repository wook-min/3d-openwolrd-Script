using System.Collections.Generic;
using UnityEngine;

public class MapManager : SingletonBase<MapManager>
{
    public readonly Vector3 MapSize = new Vector3(20, 5, 20);
    // 고저차는 일단 무시해도 괜찮나?

    private Dictionary<string, WorldObjectState> objectStates = new();

    private void OnEnable()
    {
        WorldTimeManager.Instance.OnTimeLoopReset += MapTimeLoopReset;
    }

    private void OnDisable()
    {
        WorldTimeManager.Instance.OnTimeLoopReset -= MapTimeLoopReset;
    }

    public Vector3Int WorldToMapPosition(Vector3 worldPos)
    {
        return new Vector3Int
        (
            Mathf.FloorToInt(worldPos.x / MapSize.x),
            Mathf.FloorToInt(worldPos.y / MapSize.y),
            Mathf.FloorToInt(worldPos.z / MapSize.z)
        );
    }

    public Vector3 GetMapCenter(Vector3Int mapPos)
    {
        return new Vector3
        (
            (mapPos.x + 0.5f) * MapSize.x,
            (mapPos.y + 0.5f) * MapSize.y,
            (mapPos.z + 0.5f) * MapSize.z
        );
    }

    public void MapTimeLoopReset()
    {
        
    }

}

public class WorldObjectState
{
    public string ObjectID;
    public bool IsCleared;
    public int ClearedAtLoop;
}
