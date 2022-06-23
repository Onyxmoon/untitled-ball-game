
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class DebugActionNode : ActionNode
{
    public string message;
    protected override void OnExecute() => Debug.Log($"OnStart: {message}");

    protected override void OnStop() => Debug.Log($"OnStop: {message}");

    protected override State OnUpdate()
    {
        Debug.Log($"OnUpdate: {message}");
        return State.Succeeded;
    }
}
