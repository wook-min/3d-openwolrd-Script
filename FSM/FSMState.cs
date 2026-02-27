using System.Buffers;
using UnityEngine;

public abstract class FSMState
{
    protected CharacterBase owner;
    protected CharacterBase player;

    public FSMState(CharacterBase owner)
    {
        this.owner = owner;
        this.player = owner.TargetPlayer;
    }

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnExit() { }
}
