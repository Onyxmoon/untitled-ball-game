using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class RotateToGoal : ActionNode
{
    [Range(0.0f, 360.0f)]
    public float maxRotationDelta = 1f;
    [Range(0.0f, 1.0f)]
    public float weight = 1f;
    public string scanTag;
    private GameObject target;
    private SpooferController _spooferController;
    
    protected override void OnExecute()
    {
        if (!_spooferController)
        {
            _spooferController = gameObject.GetComponent<SpooferController>();
        }
        target = GameObject.FindWithTag(scanTag);
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        Quaternion trueRotation = RotateToTarget.RotateThisToTarget(gameObject.transform, target.transform.position, maxRotationDelta, weight);
        _spooferController.SetPrimaryRotation(trueRotation);
        return State.Succeeded;
    }
}
