using UnityEngine;

public abstract class Node : ScriptableObject
{
    public State state = State.Active;
    public bool executed = false;
    public string guid;
    public Vector2 viewPosition;
    
    public State Update()
    {
        if (!executed)
        {
            OnExecute();
            executed = true;
        }

        state = OnUpdate();

        if (state == State.Failed || state == State.Succeeded)
        {
            OnStop();
            executed = false;
        }

        return state;
    }

    protected abstract void OnExecute();

    protected abstract void OnStop();

    protected abstract State OnUpdate();
    
    public enum State
    {
        Active,
        Failed,
        Succeeded
    }
}
