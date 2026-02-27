using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Event/GameEvent_String")]
public class GameEvent_String : ScriptableObject
{
    private event Action<string> listeners;

    public void Raise(string name)
    {
        listeners?.Invoke(name);
    }

    public void Register(Action<string> listener)
    {
        listeners += listener;
    }

    public void Unregister(Action<string> listener)
    {
        listeners -= listener;
    }
}
