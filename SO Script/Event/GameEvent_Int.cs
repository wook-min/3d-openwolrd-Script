using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Event/GameEvent_Int")]
public class GameEvent_Int : ScriptableObject
{
    private event Action<int> listeners;

    public void Raise(int value)
    {
        listeners?.Invoke(value);
    }

    public void Register(Action<int> listener)
    {
        listeners += listener;
    }

    public void Unregister(Action<int> listener)
    {
        listeners -= listener;
    }
}
