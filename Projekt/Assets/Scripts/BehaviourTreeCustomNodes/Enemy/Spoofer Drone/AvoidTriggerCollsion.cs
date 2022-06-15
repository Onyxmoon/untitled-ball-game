using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvoidTriggerCollsion : ActionNode
{
    public float repelForce = 3;
    public string ExceptionTag;
    private SpooferController _spooferController;
    
    protected override void OnExecute()
    {
        if (!_spooferController)
        {
            _spooferController = gameObject.GetComponent<SpooferController>();
        }
        _spooferController.SetAvoidCollisionTag(ExceptionTag);
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        _spooferController.RepelFromCollidingObject(repelForce);
        return State.Succeeded;
    }
}
