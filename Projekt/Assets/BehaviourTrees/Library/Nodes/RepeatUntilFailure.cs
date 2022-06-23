using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class RepeatUntilFailure : DecoratorNode
{
    protected override void OnExecute()
    {
        
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        var childState = child.Update();
        return childState is State.Active or State.Succeeded ? State.Active : State.Succeeded;
    }
}
