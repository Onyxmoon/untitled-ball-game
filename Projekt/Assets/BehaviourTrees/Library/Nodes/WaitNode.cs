using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class WaitNode : ActionNode
{
    public float duration = 1;
    private float _startTime;

    protected override void OnExecute()
    {
        _startTime = Time.time;
    }

    protected override void OnStop()
    {
        
    }

    protected override State OnUpdate()
    {
        if (Time.time - _startTime > duration)
        {
            return State.Succeeded;
        }
        
        return State.Active;
    }
}
