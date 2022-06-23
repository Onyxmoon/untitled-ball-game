using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class DisableNode : ActionNode
{
    
    protected override void OnExecute()
    {
        gameObject.SetActive(false);
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        return State.Succeeded;
    }
}