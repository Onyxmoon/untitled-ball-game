using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class SpooferRotateToAverageSwarm : ActionNode
{
    [Range(0.0f, 360.0f)]
    public float maxRotationDelta = 1f;
    [Range(0.0f, 1.0f)]
    public float weight = 1f;
    private SpooferHiveController _hiveController;
    private SpooferController _spooferController;
    
    protected override void OnExecute()
    {
        if (!_spooferController)
        {
            _spooferController = gameObject.GetComponent<SpooferController>();
            _hiveController = _spooferController.GetHiveReference().GetComponent<SpooferHiveController>();
        }
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        Quaternion trueRotation = RotateToTarget.RotateThisToTarget(gameObject.transform, _hiveController.GetPredictionPathAverage(), maxRotationDelta, weight);
        _spooferController.SetSecondaryRotation(trueRotation);
        return State.Succeeded;
    }
}