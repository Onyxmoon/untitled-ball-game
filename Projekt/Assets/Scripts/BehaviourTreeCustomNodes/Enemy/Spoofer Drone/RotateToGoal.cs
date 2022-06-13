using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateToGoal : ActionNode
{
    [Range(0.0f, 360.0f)]
    public float maxRotationDelta = 1f;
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
        Quaternion spooferRotation = _spooferController.transform.rotation;
        Vector3 spooferDirection = spooferRotation * Vector3.forward;
        Vector3 targetDirection = target.transform.position-_spooferController.gameObject.transform.position;
        Quaternion targetRotation = new Quaternion();
        targetRotation.SetFromToRotation(spooferDirection, targetDirection);
        Quaternion trueRotation = Quaternion.RotateTowards(_spooferController.gameObject.transform.rotation, targetRotation*_spooferController.gameObject.transform.rotation, maxRotationDelta);
        _spooferController.SetRotation(trueRotation);
        return State.Succeeded;
    }
}
