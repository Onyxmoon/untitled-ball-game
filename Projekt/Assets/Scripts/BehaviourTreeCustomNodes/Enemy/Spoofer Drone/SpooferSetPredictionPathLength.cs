using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class SpooferSetPredictionPathLength : ActionNode
{
    public float pathlength = 100f;
    private SpooferHiveController _hiveController;
    private SpooferController _spooferController;
    
    protected override void OnExecute()
    {
        if (!_spooferController)
        {
            _spooferController = gameObject.GetComponent<SpooferController>();
            _hiveController = _spooferController.GetHiveReference().GetComponent<SpooferHiveController>();
        }
        _hiveController.SetPredictionPathLength(pathlength);
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        return State.Succeeded;
    }
}