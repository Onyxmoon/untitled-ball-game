using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class DroneIsPlayerInHiveRange : ActionNode
{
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
        return _spooferController.GetIsPlayerInRange() ? State.Succeeded : State.Failed;
    }
}
