using UnityEngine;

public class FSMManager : MonoBehaviour
{
    public CharacterBase owner { get; private set; }
    public CharacterBase player { get; private set; }

    public FSMState currentFSMState { get; private set; }
    public FSMState previousState { get; private set; }
    public void Init(CharacterBase owner)
    {
        this.owner = owner;

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.GetComponent<CharacterBase>();
    }

    private void Awake()
    {
        currentFSMState = null;
        previousState = null;
    }

    public void ChangeFSMState(FSMState newFSMState)
    {
        currentFSMState?.OnExit();
        DebugLogger.Log($"[FSM] StateChange {currentFSMState} > {newFSMState}");
        currentFSMState = newFSMState;
        currentFSMState?.OnEnter();
    }

    public void SetFSMState(FSMState newFSMState)
    {
        currentFSMState = newFSMState;
    }

    public void BackupFSM()
    {
        previousState = currentFSMState;
    }

    public void RestorePreviousState()
    {
        if (previousState != null)
        {
            ChangeFSMState(previousState);
            previousState = null;
        }
    }

    public void StopFSM()
    {
        if (currentFSMState == null) return;

        ChangeFSMState(new DeathState(owner));
    }
}
