using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class FirewallTagIsColliding : ActionNode
{
    public string scanTag;
    private FirewallController _firewallController;
    
    protected override void OnExecute()
    {
        if (!_firewallController)
        {
            _firewallController = gameObject.GetComponent<FirewallController>();
        }
    }

    protected override void OnStop()
    {
        
    }

    // ReSharper disable Unity.PerformanceAnalysis
    protected override State OnUpdate()
    {
        var currentCollision = _firewallController.GetCurrentCollision();
        if (currentCollision != null && currentCollision.collider.CompareTag(scanTag))
        {
            return State.Succeeded;
        }

        return State.Failed;
    }

}
