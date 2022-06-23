using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class HiveDisableAllProjectiles : ActionNode
{
    private SpooferHiveController _spooferHiveController;
    protected override void OnExecute()
    {
        if (!_spooferHiveController)
        {
            _spooferHiveController = gameObject.GetComponent<SpooferHiveController>();
            
        }
        _spooferHiveController.DeactivateAllProjectiles();
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        return State.Succeeded;
    }
}