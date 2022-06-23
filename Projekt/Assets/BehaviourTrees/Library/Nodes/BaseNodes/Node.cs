using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public abstract class Node : ScriptableObject
{
    [HideInInspector] public State state = State.Active;
    [HideInInspector] public bool executed = false;
    [HideInInspector] public string guid;
    [HideInInspector] public Vector2 viewPosition;
    public GameObject gameObject;
    [TextArea] public string description;
    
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

    public virtual Node Clone()
    {
        return Instantiate(this);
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
