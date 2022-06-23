using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class MoveForward : ActionNode
{
    public float speedForce = 1f;
    private SpooferController _spooferController;
    
    protected override void OnExecute()
    {
        if (!_spooferController)
        {
            _spooferController = gameObject.GetComponent<SpooferController>();
        }
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        _spooferController.SetSpeed(speedForce);
        return State.Succeeded;
    }
}
