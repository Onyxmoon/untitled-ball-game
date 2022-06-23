using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class PlayerHealthNode : ActionNode
{
    [Range(-1, 1)] public float healthDelta = 0;
    
    protected override void OnExecute()
    {
        if (GameManager.Instance)
        {
            GameManager.Instance.HealthDeltaChanged(healthDelta);
        }
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        return State.Succeeded;
    }
}
