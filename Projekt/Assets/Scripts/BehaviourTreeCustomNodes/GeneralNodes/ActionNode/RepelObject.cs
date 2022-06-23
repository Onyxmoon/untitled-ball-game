using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki, refactored by Markus Huth into a generic version
/// </summary>
public class RepelObject : ActionNode
{
    public float repelForce = 3;
    private BehaviourCollisionController _behaviourCollisionController;
    protected override void OnExecute()
    {
        if (!_behaviourCollisionController)
        {
            _behaviourCollisionController = gameObject.GetComponent<BehaviourCollisionController>();
        }
    }

    protected override void OnStop()
    {

    }

    protected override State OnUpdate()
    {
        _behaviourCollisionController.RepelCollidingObject(repelForce);
        return State.Succeeded;
    }
}
