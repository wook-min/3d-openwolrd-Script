using UnityEngine;

public class StopState : FSMState
{

    public StopState(CharacterBase owner) : base(owner) 
    { owner.fsmManager.SetFSMState(this); }

    public override void OnEnter()
    {
        owner.Animator.Raw.speed = 0f;
        owner.PauseCharacter();
    }

}
