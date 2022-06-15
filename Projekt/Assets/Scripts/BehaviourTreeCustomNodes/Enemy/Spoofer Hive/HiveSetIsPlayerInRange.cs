using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiveSetIsPlayerInRange : ActionNode
{
    public bool isPlayerInRange;
    private SpooferHiveController _spooferHiveController;
    protected override void OnExecute()
    {
        if (!_spooferHiveController)
        {
            _spooferHiveController = gameObject.GetComponent<SpooferHiveController>();
            
        }
        _spooferHiveController.SetIsPlayerInRange(isPlayerInRange);
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        return State.Succeeded;
    }
}
