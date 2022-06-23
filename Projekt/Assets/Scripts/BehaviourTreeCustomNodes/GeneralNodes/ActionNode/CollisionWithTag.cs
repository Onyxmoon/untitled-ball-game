using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki, refactored by Markus Huth into a generic version
/// </summary>
public class CollisionWithTag : ActionNode

{
    public string scanTag;
    public CollisionMode collisionMode;
    private BehaviourCollisionController _behaviourCollisionController;
    
    protected override void OnExecute()
    {
        if (!_behaviourCollisionController)
        {
            _behaviourCollisionController = gameObject.GetComponent<BehaviourCollisionController>();
            _behaviourCollisionController.SetCollisionMode(collisionMode);
        }
    }

    protected override void OnStop()
    {
        
    }

    // ReSharper disable Unity.PerformanceAnalysis
    protected override State OnUpdate()
    {
        var currentCollidingObject = _behaviourCollisionController.GetCollisionInformation();
        if (currentCollidingObject != null && currentCollidingObject.collider.CompareTag(scanTag))
        {
            return State.Succeeded;
        }

        return State.Failed;
    }

}
