using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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