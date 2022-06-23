using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class LoopNode : DecoratorNode
{
    
    
    protected override void OnExecute()
    {
        
    }

    protected override void OnStop()
    {
        
    }

    protected override State OnUpdate()
    {
        child.Update();
        return State.Active;
    }
}
