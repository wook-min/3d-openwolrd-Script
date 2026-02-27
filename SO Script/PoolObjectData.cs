using UnityEngine;

[CreateAssetMenu(fileName = "PoolObjectData", menuName = "Game Data/PoolObjectData")]
public class PoolObjectData : ScriptableObject
{
    public string objectName;
    public GameObject prefab;
    public int initializeSize = 10;

    public PoolCategory category;
}

public enum PoolCategory
{
    Monster,
    Effect,
    Sound,
    Item,
    Portrait
}
